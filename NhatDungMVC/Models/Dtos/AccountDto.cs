namespace NhatDungMVC.Models.Dtos;

public class AccountDto
{
    public short AccountId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public int? Role { get; init; }
    public string RoleName { get; init; } = string.Empty;
}
