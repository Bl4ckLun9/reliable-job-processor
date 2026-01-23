using Rjp.Application.Abstractions;
using Rjp.Domain;
// ReSharper disable ConvertToPrimaryConstructor

namespace Rjp.Application;

public sealed class EnqueueJob
{
    private readonly IJobRepository _repo;

    public EnqueueJob(IJobRepository repo)
    {
        _repo = repo;
    }

    public async Task<Job> Execute(string type, string payloadJson, CancellationToken ct)
    {
        var job = new Job
        {
            Id = Guid.NewGuid(),
            Type = type,
            PayloadJson = payloadJson,
            Status = JobStatus.Pending
        };

        await _repo.Add(job, ct);
        await _repo.SaveChanges(ct);

        return job;
    }
}