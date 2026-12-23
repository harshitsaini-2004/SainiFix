namespace SainiFix.Core.Models;

/// <summary>Outcome of an operation that can fail for user-visible reasons.</summary>
public sealed record OperationResult(bool Success, string? Message = null)
{
    public static OperationResult Ok() => new(true);

    public static OperationResult Fail(string message) => new(false, message);
}
