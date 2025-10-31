using Core.Dtos;
using Core.Interfaces;
using Core.Interfaces.IRepositories;
using Core.Models;
using Microsoft.AspNetCore.Identity;

namespace Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly IPasswordHasher<User> _passwordHasher;

    public AuthService(IUserRepository userRepository, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
        _passwordHasher = new PasswordHasher<User>();
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto, string ipAddress)
    {
        // 1️⃣ Check for existing email
        var existingUser = await _userRepository.GetByEmailAsync(dto.Email);
        if (existingUser != null)
            throw new Exception("Email is already registered");

        // 2️⃣ Create new user
        var user = new User
        {
            FirstName = dto.FirstName ?? "",
            LastName = dto.LastName ?? "",
            Email = dto.Email
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

        await _userRepository.AddAsync(user);

        // 3️⃣ Generate tokens
        var accessToken = _tokenService.CreateAccessToken(user, TimeSpan.FromHours(1));
        var refreshToken = _tokenService.CreateRefreshToken(ipAddress, TimeSpan.FromDays(7));

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken.Token,
            ExpiresAt = refreshToken.Expires
        };
    }


    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto, string ipAddress)
    {
        var user = await _userRepository.GetByEmailAsync(dto.Email);
        if (user == null)
            throw new Exception("User not found");

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash!, dto.Password);
        if (result == PasswordVerificationResult.Failed)
            throw new Exception("Invalid password");

        var accessToken = _tokenService.CreateAccessToken(user, TimeSpan.FromHours(1));
        var refreshToken = _tokenService.CreateRefreshToken(ipAddress, TimeSpan.FromDays(7));

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken.Token,
            ExpiresAt = refreshToken.Expires
        };
    }

    public Task<AuthResponseDto> RefreshTokenAsync(string token, string ipAddress)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> RevokeTokenAsync(string token, string ipAddress)
    {
        // TODO: implement token revocation logic
        return await Task.FromResult(false);
    }
}
