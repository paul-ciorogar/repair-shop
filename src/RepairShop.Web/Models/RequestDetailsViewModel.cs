using RepairShop.Shared.Common;

namespace RepairShop.Web.Models;

public class RequestDetailsViewModel
{
    public Guid Id { get; set; }
    public string DeviceTypeName { get; set; } = string.Empty;
    public string DeviceModel { get; set; } = string.Empty;
    public string? DeviceSerialNumber { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string ClientEmail { get; set; } = string.Empty;
    public string? ClientPhone { get; set; }
    public string? ClientAddress { get; set; }
    public string? ClientCountry { get; set; }
    public string IssueDescription { get; set; } = string.Empty;
    public RequestStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ReceptionCompletedAt { get; set; }
    public DateTime? InvestigationCompletedAt { get; set; }
    public DateTime? BillingCompletedAt { get; set; }
    public DateTime? RepairCompletedAt { get; set; }
    public DateTime? ReturnCompletedAt { get; set; }
    public string NextStepUrl { get; set; } = string.Empty;
    public string NextStepLabel { get; set; } = string.Empty;
}
