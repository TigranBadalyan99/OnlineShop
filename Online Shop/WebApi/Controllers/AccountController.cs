using Core.Dtos.CreateDtos;
using Core.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AccountController : ControllerBase
{
    private readonly IAuthClient _authClient;

    public AccountController(IAuthClient authClient)
    {
        _authClient = authClient;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
    {
        var result = await _authClient.LoginAsync(dto);
        return Ok(result);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto)
    {
        var result = await _authClient.RegisterAsync(dto);
        return Ok(result);
    }
}