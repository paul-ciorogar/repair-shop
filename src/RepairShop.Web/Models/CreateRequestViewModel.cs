using System.ComponentModel.DataAnnotations;

namespace RepairShop.Web.Models;

public class CreateRequestViewModel
{
    [Required]
    [Display(Name = "Device Type")]
    public int DeviceTypeId { get; set; }

    [Required]
    [Display(Name = "Device Type Name")]
    public string DeviceTypeName { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Device Model")]
    public string DeviceModel { get; set; } = string.Empty;

    [Display(Name = "Serial Number")]
    public string? DeviceSerialNumber { get; set; }

    [Required]
    [Display(Name = "Your Name")]
    public string ClientName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [Display(Name = "Email")]
    public string ClientEmail { get; set; } = string.Empty;

    [Phone]
    [Display(Name = "Phone")]
    public string? ClientPhone { get; set; }

    [Display(Name = "Address")]
    public string? ClientAddress { get; set; }

    [Display(Name = "Country")]
    public string? ClientCountry { get; set; }

    [Required]
    [Display(Name = "Issue Description")]
    public string IssueDescription { get; set; } = string.Empty;
}
