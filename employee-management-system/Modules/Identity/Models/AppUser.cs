using Microsoft.AspNetCore.Identity;

namespace Identity.Models;

public class AppUser : IdentityUser<int>
{
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
    

    // Navigation 
    public ICollection<AppUserRoleBridge> Roles { get; set; }
}
