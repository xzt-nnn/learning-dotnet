using BookDemo.Models.DTO;
using BookDemo.Models.VO;
using BookDemo.Services;
using BookDemo.Utils;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BookDemo.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAccountService _accountService;
    private readonly JwtTokenService _jwtTokenService;

    public AuthController(IAccountService accountService, JwtTokenService jwtTokenService)
    {
        _accountService = accountService;
        _jwtTokenService = jwtTokenService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDTO loginDTO)
    {
        LoginResultVO result = await _accountService.LoginAsync(loginDTO);
        if (!result.Success)
        {
            return Unauthorized(new { message = result.Message });
        }

        string token = _jwtTokenService.CreateToken(result);
        return Ok(new { token, tokenType = "Bearer" });
    }

    [HttpGet("me")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public IActionResult Me()
    {
        string? userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        string? userName = User.Identity?.Name;
        string? nickName = User.FindFirst("NickName")?.Value;

        return Ok(new
        {
            userId,
            userName,
            nickName
        });
    }

}
