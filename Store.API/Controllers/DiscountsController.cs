using Microsoft.AspNetCore.Mvc;
using Store.Application.Services;

namespace Store.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DiscountsController : ControllerBase
{
    private readonly AppService _appService;

    public DiscountsController(AppService appService)
    {
        _appService = appService;
    }

    [HttpPost("friday")]
    public async Task<IActionResult> ApplyFridayDiscount()
    {
        await _appService.ApplyFridayDiscountAsync();
        return Ok(new { message = "Friday discount applied to eligible apps" });
    }
}
