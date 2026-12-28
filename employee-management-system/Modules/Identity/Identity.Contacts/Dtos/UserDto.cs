using System.ComponentModel.DataAnnotations;

namespace Identity.Contacts.Dtos;

public class UserDto
{
    public string UserName { get; set; } = null!;
    public string Email { get; set; } = null!;
    
    [Required]
    public string Password { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public bool? IsActive { get; set; } = true;
    public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;
}