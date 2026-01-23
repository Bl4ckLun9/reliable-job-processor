namespace Rjp.Domain;

public sealed class Job
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Type { get; set; } = null!;
    public string PayloadJson { get; set; } = null!;

    public JobStatus Status { get; set; } = JobStatus.Pending;

    public int Attempts { get; set; }
    public int MaxAttempts { get; set; } = 5;

    public string? IdempotencyKey { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset AvailableAt { get; set; } = DateTimeOffset.UtcNow;
}