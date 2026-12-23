using Microsoft.Extensions.Logging.Abstractions;
using SainiFix.Core.Services;
using SainiFix.Infrastructure.Data;

namespace SainiFix.Tests;

public sealed class SettingsStoreTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "sainifix-store-" + Guid.NewGuid());

    private SettingsStore CreateStore() => new(
        new SqliteSettingsRepository(Path.Combine(_directory, "t.db"), NullLogger<SqliteSettingsRepository>.Instance),
        NullLogger<SettingsStore>.Instance);

    [Fact]
    public async Task Update_validates_and_flush_persists()
    {
        var store = CreateStore();
        await store.LoadAsync();
        store.Update(s => s with { Theme = "Light", Opacity = 0.1 });
        await store.FlushAsync();

        var reloaded = CreateStore();
        await reloaded.LoadAsync();
        Assert.Equal("Light", reloaded.Current.Theme);
        Assert.Equal(0.65, reloaded.Current.Opacity);
    }

    [Fact]
    public async Task Changed_is_raised_only_when_something_changes()
    {
        var store = CreateStore();
        await store.LoadAsync();
        var count = 0;
        store.Changed += (_, _) => count++;

        store.Update(s => s with { Theme = "Dark" });
        store.Update(s => s with { Theme = "Light" });

        await store.FlushAsync();

        Assert.Equal(1, count);
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }
}
