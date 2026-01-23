using Rjp.Domain;

namespace Rjp.Application.Abstractions;

public interface IJobRepository
{
    Task<Job?> GetById(Guid id, CancellationToken ct);
    Task<Job?> GetByIdempotencyKey(string idempotencyKey, CancellationToken ct);

    Task Add(Job job, CancellationToken ct);

    /// <summary>
    /// Claims the next available job atomically (so two workers can’t take the same job).
    /// </summary>
    Task<Job?> ClaimNextAvailable(CancellationToken ct);

    Task SaveChanges(CancellationToken ct);
}