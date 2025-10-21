namespace NhatDung.Service.Models;

public class CurrentUser
{
    public short? AccountId { get; init; }
    public string DisplayName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public UserRole Role { get; init; }
}
