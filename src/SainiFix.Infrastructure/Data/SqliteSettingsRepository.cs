using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;
using SainiFix.Core.Interfaces;
using SainiFix.Core.Models;

namespace SainiFix.Infrastructure.Data;

/// <summary>SQLite implementation of <see cref="ISettingsRepository"/> using parameterized SQL and PRAGMA user_version migrations.</summary>
public sealed class SqliteSettingsRepository : ISettingsRepository
{
    /// <summary>Ordered schema migrations. Index N upgrades the database from user_version N to N + 1.</summary>
    private static readonly string[] Migrations =
    [
        """
        CREATE TABLE IF NOT EXISTS AppSettings (
            Id INTEGER PRIMARY KEY CHECK (Id = 1),
            Theme TEXT NOT NULL DEFAULT 'Dark',
            Shortcut TEXT NOT NULL DEFAULT 'Alt+X',
            AlwaysOnTop INTEGER NOT NULL DEFAULT 1,
            Opacity REAL NOT NULL DEFAULT 1.0,
            WindowWidth REAL NOT NULL DEFAULT 420,
            WindowHeight REAL NOT NULL DEFAULT 560,
            WindowX REAL,
            WindowY REAL,
            StartWithWindows INTEGER NOT NULL DEFAULT 0
        );
        INSERT OR IGNORE INTO AppSettings (Id) VALUES (1);
        """,
        "ALTER TABLE AppSettings ADD COLUMN ReduceMotion INTEGER NOT NULL DEFAULT 0;",
        "ALTER TABLE AppSettings ADD COLUMN WelcomeDismissed INTEGER NOT NULL DEFAULT 0;",
    ];

    private static int CurrentSchemaVersion => Migrations.Length;

    private readonly string _databasePath;
    private readonly string _connectionString;
    private readonly ILogger<SqliteSettingsRepository> _logger;

    public SqliteSettingsRepository(string databasePath, ILogger<SqliteSettingsRepository> logger)
    {
        _databasePath = databasePath ?? throw new ArgumentNullException(nameof(databasePath));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            Pooling = false,
        }.ToString();
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        var directory = Path.GetDirectoryName(_databasePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await using var connection = await OpenAsync(cancellationToken);

        var version = Convert.ToInt32(
            await ExecuteScalarAsync(connection, "PRAGMA user_version;", cancellationToken));

        if (version > CurrentSchemaVersion)
        {
            throw new InvalidOperationException(
                $"Database schema version {version} is newer than supported version {CurrentSchemaVersion}.");
        }

        if (version < CurrentSchemaVersion)
        {
            await using var transaction = (SqliteTransaction)await connection.BeginTransactionAsync(cancellationToken);
            for (var step = version; step < CurrentSchemaVersion; step++)
            {
                await ExecuteAsync(connection, transaction, Migrations[step], cancellationToken);
                await ExecuteAsync(connection, transaction, $"PRAGMA user_version = {step + 1};", cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
            _logger.LogInformation("Database schema upgraded from version {From} to {To}", version, CurrentSchemaVersion);
        }
    }

    public async Task<AppSettings> LoadAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Theme, Shortcut, AlwaysOnTop, Opacity, WindowWidth, WindowHeight, WindowX, WindowY, StartWithWindows, ReduceMotion, WelcomeDismissed
            FROM AppSettings WHERE Id = 1;
            """;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            _logger.LogWarning("Settings row missing; using defaults");
            return new AppSettings();
        }

        return new AppSettings
        {
            Theme = reader.GetString(0),
            Shortcut = reader.GetString(1),
            AlwaysOnTop = reader.GetInt32(2) != 0,
            Opacity = reader.GetDouble(3),
            WindowWidth = reader.GetDouble(4),
            WindowHeight = reader.GetDouble(5),
            WindowX = reader.IsDBNull(6) ? null : reader.GetDouble(6),
            WindowY = reader.IsDBNull(7) ? null : reader.GetDouble(7),
            StartWithWindows = reader.GetInt32(8) != 0,
            ReduceMotion = reader.GetInt32(9) != 0,
            WelcomeDismissed = reader.GetInt32(10) != 0,
        };
    }

    public async Task SaveAsync(AppSettings settings, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(settings);

        await using var connection = await OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO AppSettings
                (Id, Theme, Shortcut, AlwaysOnTop, Opacity, WindowWidth, WindowHeight, WindowX, WindowY, StartWithWindows, ReduceMotion, WelcomeDismissed)
            VALUES
                (1, $theme, $shortcut, $alwaysOnTop, $opacity, $width, $height, $x, $y, $startup, $reduceMotion, $welcomeDismissed)
            ON CONFLICT(Id) DO UPDATE SET
                Theme = excluded.Theme,
                Shortcut = excluded.Shortcut,
                AlwaysOnTop = excluded.AlwaysOnTop,
                Opacity = excluded.Opacity,
                WindowWidth = excluded.WindowWidth,
                WindowHeight = excluded.WindowHeight,
                WindowX = excluded.WindowX,
                WindowY = excluded.WindowY,
                StartWithWindows = excluded.StartWithWindows,
                ReduceMotion = excluded.ReduceMotion,
                WelcomeDismissed = excluded.WelcomeDismissed;
            """;
        command.Parameters.AddWithValue("$theme", settings.Theme);
        command.Parameters.AddWithValue("$shortcut", settings.Shortcut);
        command.Parameters.AddWithValue("$alwaysOnTop", settings.AlwaysOnTop ? 1 : 0);
        command.Parameters.AddWithValue("$opacity", settings.Opacity);
        command.Parameters.AddWithValue("$width", settings.WindowWidth);
        command.Parameters.AddWithValue("$height", settings.WindowHeight);
        command.Parameters.AddWithValue("$x", (object?)settings.WindowX ?? DBNull.Value);
        command.Parameters.AddWithValue("$y", (object?)settings.WindowY ?? DBNull.Value);
        command.Parameters.AddWithValue("$startup", settings.StartWithWindows ? 1 : 0);
        command.Parameters.AddWithValue("$reduceMotion", settings.ReduceMotion ? 1 : 0);
        command.Parameters.AddWithValue("$welcomeDismissed", settings.WelcomeDismissed ? 1 : 0);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private async Task<SqliteConnection> OpenAsync(CancellationToken cancellationToken)
    {
        var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }

    private static async Task<object?> ExecuteScalarAsync(SqliteConnection connection, string sql, CancellationToken ct)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        return await command.ExecuteScalarAsync(ct);
    }

    private static async Task ExecuteAsync(SqliteConnection connection, SqliteTransaction transaction, string sql, CancellationToken ct)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync(ct);
    }
}
