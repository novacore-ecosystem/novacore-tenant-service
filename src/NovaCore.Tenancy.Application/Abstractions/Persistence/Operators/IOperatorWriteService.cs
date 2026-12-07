namespace NovaCore.Tenancy.Application.Abstractions.Persistence.Operators;

public interface IOperatorWriteService
{
    /// <summary>
    /// Saves the time of a successful sign in.
    /// </summary>
    /// <param name="id">Operator id</param>
    Task RecordLoginAsync(
        Guid id,
        CancellationToken ct = default);
}
