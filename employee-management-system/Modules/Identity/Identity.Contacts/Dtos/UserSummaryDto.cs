namespace Identity.Contacts.Dtos;

public class UserSummaryDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public bool IsActive { get; set; }
    public ICollection<UserRoleDto> Roles { get; set; } = [];
}
