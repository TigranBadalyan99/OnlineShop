using Core.Dtos;

namespace Core.Interfaces;

public interface IAuthService
{
    
        /*Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto, string ipAddress);
        Task<AuthResponseDto> LoginAsync(LoginRequestDto dto, string ipAddress);
        Task<AuthResponseDto> RefreshTokenAsync(string token, string ipAddress);
        Task<bool> RevokeTokenAsync(string token, string ipAddress);*/
        
        Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto, string ipAddress);
        Task<AuthResponseDto> LoginAsync(LoginRequestDto dto, string ipAddress);
        Task<AuthResponseDto> RefreshTokenAsync(string token, string ipAddress);
        Task<bool> RevokeTokenAsync(string token, string ipAddress);

}
