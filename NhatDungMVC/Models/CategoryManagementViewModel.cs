using NhatDungMVC.Models.Dtos;
using NhatDungMVC.Models.Filters;

namespace NhatDungMVC.Models;

public class CategoryManagementViewModel
{
    public CategoryManagementViewModel()
    {
        Filter = new CategoryFilterModel();
        Form = new CategoryFormModel();
    }

    public CategoryFilterModel Filter { get; set; }

    public List<CategoryDto> Items { get; set; } = new();

    public CategoryFormModel Form { get; set; }
}
