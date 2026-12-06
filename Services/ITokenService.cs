using API.Models;

namespace API.Services;

public interface ITokenService
{
    string CreateToken(ApplicationUser user);
}
