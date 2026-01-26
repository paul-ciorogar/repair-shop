using RepairShop.Shared.Common;

namespace RepairShop.Request.Entities;

public class RepairRequest
{
    public Guid Id { get; private set; }
    public int DeviceTypeId { get; private set; }
    public string DeviceTypeName { get; private set; } = string.Empty;
    public string DeviceModel { get; private set; } = string.Empty;
    public string? DeviceSerialNumber { get; private set; }
    public string ClientName { get; private set; } = string.Empty;
    public string ClientEmail { get; private set; } = string.Empty;
    public string? ClientPhone { get; private set; }
    public string? ClientAddress { get; private set; }
    public string? ClientCountry { get; private set; }
    public string IssueDescription { get; private set; } = string.Empty;
    public RequestStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ReceptionCompletedAt { get; private set; }
    public DateTime? InvestigationCompletedAt { get; private set; }
    public DateTime? BillingCompletedAt { get; private set; }
    public DateTime? RepairCompletedAt { get; private set; }
    public DateTime? ReturnCompletedAt { get; private set; }

    private RepairRequest() { }

    public static RepairRequest Create(
        int deviceTypeId,
        string deviceTypeName,
        string deviceModel,
        string? deviceSerialNumber,
        string clientName,
        string clientEmail,
        string? clientPhone,
        string? clientAddress,
        string? clientCountry,
        string issueDescription)
    {
        return new RepairRequest
        {
            Id = Guid.NewGuid(),
            DeviceTypeId = deviceTypeId,
            DeviceTypeName = deviceTypeName,
            DeviceModel = deviceModel,
            DeviceSerialNumber = deviceSerialNumber,
            ClientName = clientName,
            ClientEmail = clientEmail,
            ClientPhone = clientPhone,
            ClientAddress = clientAddress,
            ClientCountry = clientCountry,
            IssueDescription = issueDescription,
            Status = RequestStatus.Reception,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void MarkReceptionCompleted(DateTime completedAt)
    {
        ReceptionCompletedAt = completedAt;
        Status = RequestStatus.Investigation;
    }

    public void MarkInvestigationCompleted(DateTime completedAt)
    {
        InvestigationCompletedAt = completedAt;
        Status = RequestStatus.Billing;
    }

    public void MarkBillingAccepted(DateTime completedAt)
    {
        BillingCompletedAt = completedAt;
        Status = RequestStatus.Repair;
    }

    public void MarkBillingCanceled(DateTime canceledAt)
    {
        BillingCompletedAt = canceledAt;
        Status = RequestStatus.Return;
    }

    public void MarkRepairCompleted(DateTime completedAt)
    {
        RepairCompletedAt = completedAt;
        Status = RequestStatus.Return;
    }

    public void MarkReturnCompleted(DateTime completedAt)
    {
        ReturnCompletedAt = completedAt;
        Status = RequestStatus.Completed;
    }
}
