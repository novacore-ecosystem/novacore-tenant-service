using System.Text.Json;

using NovaCore.BuildingBlock.Application.Abstractions.Outbox;
using NovaCore.BuildingBlock.Contract.Events;

using PrimitiveOutboxStore = NovaCore.BuildingBlock.Persistence.Outbox.IOutboxStore;

namespace NovaCore.Tenancy.Persistence.Reliability.Outbox;

// TEMP-BB: move to NovaCore.BuildingBlock.Persistence.Ef (every service repeats this adapter)
/// <summary>
/// Turns integration events into outbox rows of this service.
/// </summary>
public sealed class OutboxStore(
    PrimitiveOutboxStore primitiveStore,
    string serviceName) : IOutboxStore
{
    /// <summary>
    /// Stages an event on the topic of this service.
    /// </summary>
    /// <param name="integrationEvent">Event</param>
    public Task EnqueueAsync<TEvent>(
        TEvent integrationEvent,
        CancellationToken ct = default)
        where TEvent : class, IIntegrationEvent
        => primitiveStore.EnqueueAsync(
            integrationEvent.EventType,
            $"{serviceName}.{integrationEvent.EventType.ToLowerInvariant()}",
            JsonSerializer.Serialize(integrationEvent),
            integrationEvent.CorrelationId,
            ct);

    /// <summary>
    /// Gets rows waiting to be published.
    /// </summary>
    /// <param name="batchSize">Most rows to return</param>
    /// <returns>A collection of rows</returns>
    public async Task<IReadOnlyList<OutboxMessageSnapshot>> GetUnprocessedAsync(
        int batchSize,
        CancellationToken ct = default)
    {
        var rows = await primitiveStore.GetUnprocessedAsync(batchSize, ct);

        return [.. rows.Select(ToSnapshot)];
    }

    /// <summary>
    /// Gets specific rows.
    /// </summary>
    /// <param name="ids">Row ids</param>
    /// <returns>A collection of rows</returns>
    public async Task<IReadOnlyList<OutboxMessageSnapshot>> GetByIdsAsync(
        IReadOnlyList<Guid> ids,
        CancellationToken ct = default)
    {
        var rows = await primitiveStore.GetByIdsAsync(ids, ct);

        return [.. rows.Select(ToSnapshot)];
    }

    /// <summary>
    /// Marks a row as published.
    /// </summary>
    /// <param name="id">Row id</param>
    public Task MarkProcessedAsync(
        Guid id,
        CancellationToken ct = default) => primitiveStore.MarkProcessedAsync(id, ct);

    /// <summary>
    /// Records a publish failure.
    /// </summary>
    /// <param name="id">Row id</param>
    /// <param name="error">Error message</param>
    public Task MarkFailedAsync(
        Guid id,
        string error,
        CancellationToken ct = default) => primitiveStore.MarkFailedAsync(
            id,
            error,
            ct);

    /// <summary>
    /// Deletes old published rows.
    /// </summary>
    /// <param name="olderThanUtc">Age limit</param>
    /// <param name="batchSize">Most rows to delete</param>
    /// <returns>Number of deleted rows</returns>
    public Task<int> DeleteProcessedBeforeAsync(
        DateTime olderThanUtc,
        int batchSize,
        CancellationToken ct = default) => primitiveStore.DeleteProcessedBeforeAsync(
            olderThanUtc,
            batchSize,
            ct);

    /// <summary>
    /// Maps a stored row.
    /// </summary>
    /// <param name="row">Stored row</param>
    /// <returns>The snapshot</returns>
    private static OutboxMessageSnapshot ToSnapshot(NovaCore.BuildingBlock.Persistence.Outbox.OutboxMessageSnapshot row)
        => new(
            row.Id,
            row.EventType,
            row.Topic,
            row.Payload,
            row.CorrelationId,
            row.ActorId,
            row.ActorType,
            row.CreatedAt,
            row.ProcessedAt,
            row.Error,
            row.RetryCount);
}
