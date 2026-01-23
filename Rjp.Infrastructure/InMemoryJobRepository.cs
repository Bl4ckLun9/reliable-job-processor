using System.Collections.Concurrent;
using Rjp.Application.Abstractions;
using Rjp.Domain;

namespace Rjp.Infrastructure;

public sealed class InMemoryJobRepository : IJobRepository
{
    private static readonly ConcurrentDictionary<Guid, Job> Jobs = new();

    public Task Add(Job job, CancellationToken ct)
    {
        Jobs[job.Id] = job;
        return Task.CompletedTask;
    }

    public Task SaveChanges(CancellationToken ct)
    {
        // In memory = nothing to persist
        return Task.CompletedTask;
    }
}