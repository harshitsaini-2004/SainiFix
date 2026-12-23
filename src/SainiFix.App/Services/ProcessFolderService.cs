using System.Diagnostics;
using SainiFix.Core.Interfaces;
using SainiFix.Core.Models;

namespace SainiFix.App.Services;

/// <summary>Opens a folder with the platform's file manager (Explorer, Finder or xdg-open).</summary>
public sealed class ProcessFolderService : IFolderService
{
    public OperationResult Open(string path)
    {
        try
        {
            Directory.CreateDirectory(path);

            var (fileName, argument) =
                OperatingSystem.IsWindows() ? ("explorer.exe", $"\"{path}\"") :
                OperatingSystem.IsMacOS() ? ("open", $"\"{path}\"") :
                ("xdg-open", $"\"{path}\"");

            Process.Start(new ProcessStartInfo(fileName, argument) { UseShellExecute = false });
            return OperationResult.Ok();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.ComponentModel.Win32Exception)
        {
            return OperationResult.Fail($"The folder could not be opened: {ex.Message}");
        }
    }
}
