using System.Runtime.Versioning;
using Microsoft.Win32;
using SainiFix.Core.Interfaces;
using SainiFix.Core.Models;

namespace SainiFix.App.Platforms.Windows;

/// <summary>Launch at login through the per-user Run registry key (no administrator rights).</summary>
[SupportedOSPlatform("windows")]
public sealed class WindowsStartupService : IStartupService
{
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "SainiFix";

    public bool IsSupported => true;

    public string? UnsupportedReason => null;

    public bool IsEnabled()
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath);
        return key?.GetValue(ValueName) is string;
    }

    public OperationResult SetEnabled(bool enabled)
    {
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(RunKeyPath, writable: true);
            if (!enabled)
            {
                key.DeleteValue(ValueName, throwOnMissingValue: false);
                return OperationResult.Ok();
            }

            var path = Environment.ProcessPath;
            if (string.IsNullOrEmpty(path) ||
                string.Equals(Path.GetFileNameWithoutExtension(path), "dotnet", StringComparison.OrdinalIgnoreCase))
            {
                return OperationResult.Fail(
                    "Launch at login needs the published SainiFix.exe. It isn't available when started with 'dotnet run'.");
            }

            key.SetValue(ValueName, $"\"{path}\"");
            return OperationResult.Ok();
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or System.Security.SecurityException or IOException)
        {
            return OperationResult.Fail($"Windows did not allow this change: {ex.Message}");
        }
    }
}
