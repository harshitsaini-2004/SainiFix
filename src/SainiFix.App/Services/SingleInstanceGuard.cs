using System.IO.Pipes;
using Serilog;

namespace SainiFix.App.Services;

/// <summary>
/// Allows one SainiFix per user. A second launch asks the running instance to show its window and exits,
/// so there are never duplicate overlays, tray icons or shortcut registrations.
/// </summary>
internal sealed class SingleInstanceGuard : IDisposable
{
    private readonly Mutex _mutex;
    private readonly string _pipeName;
    private readonly CancellationTokenSource _cts = new();
    private int _listening;

    private SingleInstanceGuard(string name)
    {
        _pipeName = name + ".show";
        _mutex = new Mutex(initiallyOwned: true, name, out var created);
        IsFirstInstance = created;
    }

    public bool IsFirstInstance { get; }

    public static SingleInstanceGuard Acquire() => new($"SainiFix.{Environment.UserName}");

    /// <summary>Asks the already-running instance to show itself.</summary>
    public void NotifyExistingInstance()
    {
        try
        {
            using var client = new NamedPipeClientStream(".", _pipeName, PipeDirection.Out);
            client.Connect(1000);
            client.WriteByte(1);
        }
        catch (Exception ex) when (ex is TimeoutException or IOException)
        {
            Log.Warning(ex, "Could not reach the running SainiFix instance");
        }
    }

    /// <summary>Starts listening for show requests from later launches. Calling it again has no effect.</summary>
    public void StartListening(Action onShowRequested)
    {
        if (Interlocked.Exchange(ref _listening, 1) == 1)
        {
            return;
        }

        _ = Task.Run(async () =>
        {
            const int maxConsecutiveFailures = 8;
            var failures = 0;

            while (!_cts.IsCancellationRequested)
            {
                try
                {
                    await using var server = new NamedPipeServerStream(
                        _pipeName, PipeDirection.In, NamedPipeServerStream.MaxAllowedServerInstances,
                        PipeTransmissionMode.Byte, PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
                    await server.WaitForConnectionAsync(_cts.Token);
                    failures = 0;
                    if (await server.ReadAsync(new byte[1], _cts.Token) > 0)
                    {
                        onShowRequested();
                    }
                }
                catch (OperationCanceledException)
                {
                    return;
                }
                catch (Exception ex)
                {
                    failures++;
                    if (failures >= maxConsecutiveFailures)
                    {
                        Log.Error(ex, "Single-instance listener stopped after {Failures} consecutive failures", failures);
                        return;
                    }

                    Log.Warning(ex, "Single-instance listener error ({Failures}/{Max}); retrying", failures, maxConsecutiveFailures);
                    try
                    {
                        await Task.Delay(TimeSpan.FromSeconds(Math.Min(30, 0.5 * Math.Pow(2, failures))), _cts.Token);
                    }
                    catch (OperationCanceledException)
                    {
                        return;
                    }
                }
            }
        });
    }

    public void Dispose()
    {
        _cts.Cancel();
        if (IsFirstInstance)
        {
            _mutex.ReleaseMutex();
        }

        _mutex.Dispose();
        _cts.Dispose();
    }
}
