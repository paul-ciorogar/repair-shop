namespace RepairShop.Repair.Entities;

public enum RepairStatus
{
    Pending,
    InProgress,
    Completed
}

public class RepairRecord
{
    public Guid Id { get; private set; }
    public Guid RequestId { get; private set; }
    public RepairStatus Status { get; private set; }
    public DateTime? StartedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public string? RepairNotes { get; private set; }

    private RepairRecord() { }

    public static RepairRecord Create(Guid requestId)
    {
        return new RepairRecord
        {
            Id = Guid.NewGuid(),
            RequestId = requestId,
            Status = RepairStatus.Pending
        };
    }

    public void Start()
    {
        Status = RepairStatus.InProgress;
        StartedAt = DateTime.UtcNow;
    }

    public void Complete(string? repairNotes)
    {
        Status = RepairStatus.Completed;
        CompletedAt = DateTime.UtcNow;
        RepairNotes = repairNotes;
    }
}
