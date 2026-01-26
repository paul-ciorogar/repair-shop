using RepairShop.Shared.Common;

namespace RepairShop.Web.Models;

public class RequestListViewModel
{
    public Guid Id { get; set; }
    public string DeviceTypeName { get; set; } = string.Empty;
    public string DeviceModel { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string ClientEmail { get; set; } = string.Empty;
    public RequestStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public string NextStepUrl { get; set; } = string.Empty;
    public string NextStepLabel { get; set; } = string.Empty;
}

public class RequestListPageViewModel
{
    public IReadOnlyList<RequestListViewModel> Requests { get; set; } = [];
}
