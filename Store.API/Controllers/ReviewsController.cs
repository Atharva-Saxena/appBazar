using Microsoft.AspNetCore.Mvc;
using Store.Application.Services;

namespace Store.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewsController : ControllerBase
{
    private readonly ReviewService _reviewService;

    public ReviewsController(ReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    [HttpPost]
    public async Task<IActionResult> AddReview([FromBody] AddReviewRequest request)
    {
        var review = await _reviewService.AddReviewAsync(request.UserId, request.AppId, request.Rating, request.Comment);
        return Ok(review);
    }

    [HttpGet("app/{appId}")]
    public async Task<IActionResult> GetAppReviews(int appId)
    {
        var reviews = await _reviewService.GetAppReviewsAsync(appId);
        return Ok(reviews);
    }
}

public record AddReviewRequest(int UserId, int AppId, int Rating, string Comment);
