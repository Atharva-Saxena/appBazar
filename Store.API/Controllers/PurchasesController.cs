using Microsoft.AspNetCore.Mvc;
using Store.Application.Services;

namespace Store.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PurchasesController : ControllerBase
{
    private readonly PurchaseService _purchaseService;

    public PurchasesController(PurchaseService purchaseService)
    {
        _purchaseService = purchaseService;
    }

    [HttpPost]
    public async Task<IActionResult> Purchase([FromBody] PurchaseRequest request)
    {
        var purchase = await _purchaseService.PurchaseAppAsync(request.UserId, request.AppId);
        return Ok(purchase);
    }

    [HttpPost("{id}/refund")]
    public async Task<IActionResult> Refund(int id)
    {
        await _purchaseService.RefundPurchaseAsync(id);
        return Ok();
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetHistory(int userId)
    {
        var purchases = await _purchaseService.GetPurchaseHistoryAsync(userId);
        return Ok(purchases);
    }
}

public record PurchaseRequest(int UserId, int AppId);
