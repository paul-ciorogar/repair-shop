using System.ComponentModel.DataAnnotations;

namespace RepairShop.Web.Models;

public class InvestigationViewModel
{
    public Guid RequestId { get; set; }
    public string DeviceTypeName { get; set; } = string.Empty;
    public string DeviceModel { get; set; } = string.Empty;
    public string IssueDescription { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Diagnostic Results")]
    public string DiagnosticResults { get; set; } = string.Empty;
}
