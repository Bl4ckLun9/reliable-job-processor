namespace Rjp.Domain;

public sealed class Job
{
    public Guid Id { get; set; }
    public required string Type { get; set; }
    public required string PayloadJson { get; set; }
    public JobStatus Status { get; set; }
}