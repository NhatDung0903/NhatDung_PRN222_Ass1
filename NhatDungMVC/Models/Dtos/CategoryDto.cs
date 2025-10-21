namespace NhatDungMVC.Models.Dtos;

public class CategoryDto
{
    public short CategoryId { get; init; }
    public string CategoryName { get; init; } = string.Empty;
    public string CategoryDescription { get; init; } = string.Empty;
    public bool? IsActive { get; init; }
}
