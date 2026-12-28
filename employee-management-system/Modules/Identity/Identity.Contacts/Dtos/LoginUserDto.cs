using System.ComponentModel.DataAnnotations;

namespace Identity.Contacts.Dtos;

public class LoginUserDto
{
    public string? UserName { get; set; }
    public string? Email { get; set; }
    [Required] public string Password { get; set; } = null!;
}