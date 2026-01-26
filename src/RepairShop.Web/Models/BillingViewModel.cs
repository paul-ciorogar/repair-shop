using System.ComponentModel.DataAnnotations;
using RepairShop.Billing.Entities;

namespace RepairShop.Web.Models;

public class BillingViewModel
{
    public Guid RequestId { get; set; }
    public Guid? BillingId { get; set; }
    public string DeviceTypeName { get; set; } = string.Empty;
    public string DeviceModel { get; set; } = string.Empty;
    public string IssueDescription { get; set; } = string.Empty;

    [Required]
    [Range(0.01, 100000)]
    [Display(Name = "Total Cost")]
    public decimal TotalCost { get; set; }

    public BillingStatus? Status { get; set; }
    public bool HasExistingBilling => BillingId.HasValue;
}
