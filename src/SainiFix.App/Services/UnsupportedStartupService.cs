using SainiFix.Core.Interfaces;
using SainiFix.Core.Models;

namespace SainiFix.App.Services;

/// <summary>Used where launch-at-login is not implemented yet (macOS and Linux).</summary>
public sealed class UnsupportedStartupService : IStartupService
{
    public bool IsSupported => false;

    private const string Reason = "Launch at login is only implemented for Windows in this version.";

    public string? UnsupportedReason => Reason;

    public bool IsEnabled() => false;

    public OperationResult SetEnabled(bool enabled) => OperationResult.Fail(Reason);
}
