using Microsoft.AspNetCore.Mvc;
using Store.Application.Services;

namespace Store.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly UserService _userService;

    public UsersController(UserService userService)
    {
        _userService = userService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var user = await _userService.RegisterUserAsync(request.Name, request.Email);
        return Ok(user);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProfile(int id)
    {
        var user = await _userService.GetUserProfileAsync(id);
        if (user == null)
            return NotFound();
        return Ok(user);
    }
}

public record RegisterRequest(string Name, string Email);
