using System.ComponentModel.DataAnnotations;
using RepairShop.Return.Entities;

namespace RepairShop.Web.Models;

public class ReturnViewModel
{
    public Guid RequestId { get; set; }
    public Guid? ReturnId { get; set; }
    public string DeviceTypeName { get; set; } = string.Empty;
    public string DeviceModel { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string? ClientAddress { get; set; }
    public ReturnStatus? Status { get; set; }

    [Display(Name = "Tracking ID")]
    public string? TrackingId { get; set; }

    public bool HasReturnRecord => ReturnId.HasValue;
    public bool CanInitiate => Status == ReturnStatus.Pending;
    public bool CanComplete => Status == ReturnStatus.Shipped;
}
