using SainiFix.Core.Models;

namespace SainiFix.Core.Interfaces;

/// <summary>Launch-at-login. Only ever enabled by an explicit user action.</summary>
public interface IStartupService
{
    bool IsSupported { get; }

    /// <summary>Why the feature is unavailable, or null when supported.</summary>
    string? UnsupportedReason { get; }

    bool IsEnabled();

    OperationResult SetEnabled(bool enabled);
}
