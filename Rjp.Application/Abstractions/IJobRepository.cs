using Rjp.Domain;

namespace Rjp.Application.Abstractions;

public interface IJobRepository
{
    Task Add(Job job, CancellationToken ct);
    Task SaveChanges(CancellationToken ct);
}