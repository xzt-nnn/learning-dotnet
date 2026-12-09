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

    private readonly IUserService _userService;

    public AuthController(IAccountService accountService, JwtTokenService jwtTokenService, IUserService userService)
    {
        _accountService = accountService;
        _jwtTokenService = jwtTokenService;
        _userService = userService;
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

    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails),StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails),StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(RegisterDTO registerDTO)
    {
        RegisterResultVO result = await _accountService.RegisterAsync(registerDTO);
        if (!result.Success)
        {
            return Problem(
                title:"注册失败",
                detail:result.Message,
                statusCode:StatusCodes.Status409Conflict);
        }
        return StatusCode(StatusCodes.Status201Created, new
        {
            userId = result.UserId,
            message = result.Message
        });
    }

    [HttpGet("detail")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ProducesResponseType(typeof(UserDetailVO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Detail()
    {
        string? userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdValue))
        {
            return Unauthorized();
        }

        int userId;
        if(!int.TryParse(userIdValue,out userId))
        {
            return BadRequest();
        }

        UserDetailVO result = await _userService.getUserDetail(userId);
        if (result == null)
        {
            return NotFound();
        }
        return Ok(result);
    }

    [HttpPost("edit")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ProducesResponseType(typeof(UserDetailVO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Edit(UserEditDTO userEditDTO)
    {
        string? userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdValue))
        {
            return Unauthorized();
        }

        int userId;
        if (!int.TryParse(userIdValue, out userId))
        {
            return BadRequest();
        }
        await _userService.EditUser(userId, userEditDTO);
        return Ok();
    }

    [HttpPost("upload")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> UploadImage(IFormFile imageFile)
    {
        string? userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdValue))
        {
            return Unauthorized();
        }

        int userId;
        if (!int.TryParse(userIdValue, out userId))
        {
            return BadRequest();
        }
        string messgae = await _userService.UploadAvatar(userId, imageFile);
        return Ok(messgae);
    }


}
