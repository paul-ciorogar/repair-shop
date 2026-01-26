namespace RepairShop.Reception.Entities;

public class ReceptionRecord
{
    public Guid Id { get; private set; }
    public Guid RequestId { get; private set; }
    public DateTime ReceivedAt { get; private set; }

    private ReceptionRecord() { }

    public static ReceptionRecord Create(Guid requestId)
    {
        return new ReceptionRecord
        {
            Id = Guid.NewGuid(),
            RequestId = requestId,
            ReceivedAt = DateTime.UtcNow
        };
    }
}
