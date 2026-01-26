using RepairShop.Shared.Common;

namespace RepairShop.Request.Services;

public class NextStepService
{
    public string GetNextStepUrl(Guid requestId, RequestStatus status)
    {
        return status switch
        {
            RequestStatus.Reception => $"/Reception/Index/{requestId}",
            RequestStatus.Investigation => $"/Investigation/Index/{requestId}",
            RequestStatus.Billing => $"/Billing/Index/{requestId}",
            RequestStatus.Repair => $"/Repair/Index/{requestId}",
            RequestStatus.Return => $"/Return/Index/{requestId}",
            RequestStatus.Completed => $"/Request/Details/{requestId}",
            RequestStatus.Canceled => $"/Request/Details/{requestId}",
            _ => $"/Request/Details/{requestId}"
        };
    }

    public string GetNextStepLabel(RequestStatus status)
    {
        return status switch
        {
            RequestStatus.Reception => "Complete Reception",
            RequestStatus.Investigation => "Complete Investigation",
            RequestStatus.Billing => "Process Billing",
            RequestStatus.Repair => "Process Repair",
            RequestStatus.Return => "Process Return",
            RequestStatus.Completed => "View Details",
            RequestStatus.Canceled => "View Details",
            _ => "View Details"
        };
    }
}
