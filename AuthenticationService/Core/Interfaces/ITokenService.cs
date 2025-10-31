using Core.Models;

namespace Core.Interfaces;

public interface ITokenService 
{
    string CreateAccessToken(User user, TimeSpan validFor);
    RefreshToken CreateRefreshToken(string ipAddress, TimeSpan ttl);
}