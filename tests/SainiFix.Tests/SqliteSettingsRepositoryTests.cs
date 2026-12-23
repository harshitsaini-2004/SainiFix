using Microsoft.Extensions.Logging.Abstractions;
using SainiFix.Core.Models;
using SainiFix.Infrastructure.Data;

namespace SainiFix.Tests;

public sealed class SqliteSettingsRepositoryTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "sainifix-tests-" + Guid.NewGuid());

    private SqliteSettingsRepository CreateRepository() =>
        new(Path.Combine(_directory, "test.db"), NullLogger<SqliteSettingsRepository>.Instance);

    [Fact]
    public async Task Fresh_database_returns_default_settings()
    {
        var repository = CreateRepository();
        await repository.InitializeAsync();

        Assert.Equal(new AppSettings(), await repository.LoadAsync());
    }

    [Fact]
    public async Task Saved_settings_survive_a_new_repository_instance()
    {
        var first = CreateRepository();
        await first.InitializeAsync();
        var saved = new AppSettings { Theme = "Light", Opacity = 0.8, WindowX = 100, WindowY = 50, AlwaysOnTop = false, WelcomeDismissed = true };
        await first.SaveAsync(saved);

        var second = CreateRepository();
        await second.InitializeAsync();

        Assert.Equal(saved, await second.LoadAsync());
    }

    [Fact]
    public async Task Initialize_is_idempotent()
    {
        var repository = CreateRepository();
        await repository.InitializeAsync();
        await repository.InitializeAsync();
    }

    [Fact]
    public async Task Database_at_schema_version_1_is_upgraded_and_keeps_its_data()
    {
        Directory.CreateDirectory(_directory);
        var path = Path.Combine(_directory, "test.db");
        await using (var connection = new Microsoft.Data.Sqlite.SqliteConnection($"Data Source={path};Pooling=False"))
        {
            await connection.OpenAsync();
            await using var command = connection.CreateCommand();
            command.CommandText = """
                CREATE TABLE AppSettings (
                    Id INTEGER PRIMARY KEY CHECK (Id = 1), Theme TEXT NOT NULL DEFAULT 'Dark',
                    Shortcut TEXT NOT NULL DEFAULT 'Alt+X', AlwaysOnTop INTEGER NOT NULL DEFAULT 1,
                    Opacity REAL NOT NULL DEFAULT 1.0, WindowWidth REAL NOT NULL DEFAULT 420,
                    WindowHeight REAL NOT NULL DEFAULT 560, WindowX REAL, WindowY REAL,
                    StartWithWindows INTEGER NOT NULL DEFAULT 0);
                INSERT INTO AppSettings (Id, Theme, WindowX) VALUES (1, 'Light', 42);
                PRAGMA user_version = 1;
                """;
            await command.ExecuteNonQueryAsync();
        }

        var repository = CreateRepository();
        await repository.InitializeAsync();
        var loaded = await repository.LoadAsync();

        Assert.Equal("Light", loaded.Theme);
        Assert.Equal(42, loaded.WindowX);
        Assert.False(loaded.ReduceMotion);

        await repository.SaveAsync(loaded with { ReduceMotion = true });
        Assert.True((await repository.LoadAsync()).ReduceMotion);
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }
}
