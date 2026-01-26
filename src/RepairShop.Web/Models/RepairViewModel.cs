using System.ComponentModel.DataAnnotations;
using RepairShop.Repair.Entities;

namespace RepairShop.Web.Models;

public class RepairViewModel
{
    public Guid RequestId { get; set; }
    public Guid? RepairId { get; set; }
    public string DeviceTypeName { get; set; } = string.Empty;
    public string DeviceModel { get; set; } = string.Empty;
    public string IssueDescription { get; set; } = string.Empty;
    public RepairStatus? Status { get; set; }
    public DateTime? StartedAt { get; set; }

    [Display(Name = "Repair Notes")]
    public string? RepairNotes { get; set; }

    public bool HasRepairRecord => RepairId.HasValue;
    public bool CanStart => Status == RepairStatus.Pending;
    public bool CanComplete => Status == RepairStatus.InProgress;
}
