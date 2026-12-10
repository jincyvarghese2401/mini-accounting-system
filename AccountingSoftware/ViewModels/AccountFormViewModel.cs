using AccountingSoftware.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AccountingSoftware.ViewModels;

public class AccountFormViewModel
{
    public Account Account { get; set; } = new();

    public List<SelectListItem> Countries { get; set; } = new();
    public List<SelectListItem> AccountTypes { get; set; } = new();
}
