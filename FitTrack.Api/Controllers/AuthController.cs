using FitTrack.Core.DTOs;
using FitTrack.Core.Entities;
using FitTrack.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FitTrack.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;

    public AuthController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        try
        {
            var member = new Member
            {
                Name = request.Name,
                Email = request.Email
            };

            var createdMember = await _userService.CreateMemberAsync(member, request.Password);
            return Ok(new { createdMember.Id, createdMember.Name, createdMember.Email });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var token = await _userService.LoginAsync(request);
        if (token == null)
        {
            return Unauthorized(new { Message = "Invalid email or password." });
        }

        return Ok(new { Token = token });
    }
}
