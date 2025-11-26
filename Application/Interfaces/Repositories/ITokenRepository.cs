using Carbon.API.Domain.Entities;

namespace Carbon.API.Application.Interfaces.Repositories;

public interface ITokenRepository
{
    public string CreateJWTToken (AppUser user, List<string> roles);
}