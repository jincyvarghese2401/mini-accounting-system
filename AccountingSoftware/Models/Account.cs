using System.ComponentModel.DataAnnotations;

namespace AccountingSoftware.Models;

public class Account
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Account code is required")]
    [StringLength(20)]
    [RegularExpression(@"^[A-Za-z0-9\-]+$", ErrorMessage = "Use only letters, numbers and dashes")]
    [Display(Name = "Account Code")]
    public string AccountCode { get; set; } = "";

    [Required(ErrorMessage = "Account name is required")]
    [StringLength(100)]
    [Display(Name = "Account Name")]
    public string AccountName { get; set; } = "";

    [Required(ErrorMessage = "Please select an account type")]
    [Display(Name = "Account Type")]
    public string AccountType { get; set; } = "";

    /// <summary>Country code, for example AE</summary>
    public string? Country { get; set; }

    /// <summary>Country name, filled only when reading the list</summary>
    public string? CountryName { get; set; }
}
