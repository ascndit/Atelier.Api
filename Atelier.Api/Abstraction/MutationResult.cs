namespace Atelier.Api.Abstraction;

public sealed record MutationResult(
    int? EntityId,
    bool Found,
    string? ErrorField,
    string? ErrorMessage)
{
    public bool IsSuccess => Found && ErrorMessage is null;

    public static MutationResult NotFound() => new(null, false, null, null);
    public static MutationResult Fail(string field, string message) => new(null, true, field, message);
    public static MutationResult Ok(int? id = null) => new(id, true, null, null);
}