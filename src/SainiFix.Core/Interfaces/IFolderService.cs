using SainiFix.Core.Models;

namespace SainiFix.Core.Interfaces;

/// <summary>Opens a folder in the operating system's file manager.</summary>
public interface IFolderService
{
    OperationResult Open(string path);
}
