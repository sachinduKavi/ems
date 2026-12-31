using Identity.Models;

namespace Identity.Services.TokenService;

public interface ITokenService
{
    public string CreateJwt(AppUser user, List<string?> roles);
}