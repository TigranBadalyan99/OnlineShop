using Core.Dtos.CreateDtos;
using Core.Dtos.responseDtos;

namespace Core.Interfaces.IServices;

public interface IAuthClient
{
    Task<AuthResponseDto> LoginAsync(LoginRequestDto dto);
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto);
    Task<AuthResponseDto> RefreshTokenAsync(RefreshRequestDto dto); 
}