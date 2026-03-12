using Microsoft.AspNetCore.Mvc;
using Store.Application.Services;

namespace Store.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppsController : ControllerBase
{
    private readonly AppService _appService;

    public AppsController(AppService appService)
    {
        _appService = appService;
    }

    [HttpPost("publish")]
    public async Task<IActionResult> Publish([FromBody] PublishAppRequest request)
    {
        var app = await _appService.PublishAppAsync(request.Name, request.Category, request.Price, request.DeveloperId);
        return Ok(app);
    }

    [HttpPut("{id}/price")]
    public async Task<IActionResult> UpdatePrice(int id, [FromBody] UpdatePriceRequest request)
    {
        await _appService.UpdateAppPriceAsync(id, request.NewPrice);
        return Ok();
    }

    [HttpPost("{id}/feature")]
    public async Task<IActionResult> Feature(int id)
    {
        await _appService.FeatureAppAsync(id);
        return Ok();
    }

    [HttpGet("featured")]
    public async Task<IActionResult> GetFeatured()
    {
        var apps = await _appService.GetFeaturedAppsAsync();
        return Ok(apps);
    }

    [HttpGet("top-rated")]
    public async Task<IActionResult> GetTopRated([FromQuery] int count = 10)
    {
        var apps = await _appService.GetTopRatedAppsAsync(count);
        return Ok(apps);
    }

    [HttpGet("on-sale")]
    public async Task<IActionResult> GetOnSale()
    {
        var apps = await _appService.GetAppsOnSaleAsync();
        return Ok(apps);
    }
}

public record PublishAppRequest(string Name, string Category, decimal Price, int DeveloperId);
public record UpdatePriceRequest(decimal NewPrice);
