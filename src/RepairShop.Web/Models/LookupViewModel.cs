using System.ComponentModel.DataAnnotations;

namespace RepairShop.Web.Models;

public class LookupViewModel
{
    [Required]
    [EmailAddress]
    [Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    public IReadOnlyList<RequestListViewModel>? Results { get; set; }
}
