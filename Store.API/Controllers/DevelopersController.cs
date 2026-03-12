using Microsoft.AspNetCore.Mvc;
using Store.Application.Interfaces;
using Store.Domain.Entities;

namespace Store.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DevelopersController : ControllerBase
{
    private readonly IDeveloperRepository _developerRepository;

    public DevelopersController(IDeveloperRepository developerRepository)
    {
        _developerRepository = developerRepository;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDeveloperRequest request)
    {
        var developer = new Developer
        {
            Name = request.Name,
            Email = request.Email,
            CompanyName = request.CompanyName
        };

        await _developerRepository.AddAsync(developer);
        return Ok(developer);
    }
}

public record RegisterDeveloperRequest(string Name, string Email, string CompanyName);
