using Microsoft.AspNetCore.Mvc.Rendering;
using NhatDungMVC.Models.Dtos;
using NhatDungMVC.Models.Filters;

namespace NhatDungMVC.Models;

public class AccountManagementViewModel
{
    public AccountManagementViewModel()
    {
        Filter = new AccountFilterModel();
        Form = new AccountFormModel();
    }

    public AccountFilterModel Filter { get; set; }

    public List<AccountDto> Items { get; set; } = new();

    public List<SelectListItem> RoleOptions { get; set; } = new();

    public AccountFormModel Form { get; set; }
}
