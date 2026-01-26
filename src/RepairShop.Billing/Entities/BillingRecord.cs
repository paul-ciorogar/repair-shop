namespace RepairShop.Billing.Entities;

public enum BillingStatus
{
    Pending,
    Accepted,
    Canceled
}

public class BillingRecord
{
    public Guid Id { get; private set; }
    public Guid RequestId { get; private set; }
    public DateTime GeneratedAt { get; private set; }
    public decimal TotalCost { get; private set; }
    public BillingStatus Status { get; private set; }

    private BillingRecord() { }

    public static BillingRecord Create(Guid requestId, decimal totalCost)
    {
        return new BillingRecord
        {
            Id = Guid.NewGuid(),
            RequestId = requestId,
            GeneratedAt = DateTime.UtcNow,
            TotalCost = totalCost,
            Status = BillingStatus.Pending
        };
    }

    public void Accept()
    {
        Status = BillingStatus.Accepted;
    }

    public void Cancel()
    {
        Status = BillingStatus.Canceled;
    }
}
