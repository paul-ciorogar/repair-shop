namespace RepairShop.Return.Entities;

public enum ReturnStatus
{
    Pending,
    Shipped,
    Delivered
}

public class ReturnRecord
{
    public Guid Id { get; private set; }
    public Guid RequestId { get; private set; }
    public string? TrackingId { get; private set; }
    public ReturnStatus Status { get; private set; }
    public DateTime? ShippedAt { get; private set; }
    public DateTime? DeliveredAt { get; private set; }

    private ReturnRecord() { }

    public static ReturnRecord Create(Guid requestId)
    {
        return new ReturnRecord
        {
            Id = Guid.NewGuid(),
            RequestId = requestId,
            Status = ReturnStatus.Pending
        };
    }

    public void Initiate(string trackingId)
    {
        TrackingId = trackingId;
        Status = ReturnStatus.Shipped;
        ShippedAt = DateTime.UtcNow;
    }

    public void Complete()
    {
        Status = ReturnStatus.Delivered;
        DeliveredAt = DateTime.UtcNow;
    }
}
