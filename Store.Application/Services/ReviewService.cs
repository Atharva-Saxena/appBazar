using Store.Application.Interfaces;
using Store.Domain.Entities;

namespace Store.Application.Services;

public class ReviewService
{
    private readonly IReviewRepository _reviewRepository;
    private readonly IAppRepository _appRepository;
    private readonly IPurchaseRepository _purchaseRepository;

    public ReviewService(IReviewRepository reviewRepository, IAppRepository appRepository, IPurchaseRepository purchaseRepository)
    {
        _reviewRepository = reviewRepository;
        _appRepository = appRepository;
        _purchaseRepository = purchaseRepository;
    }

    public async Task<Review> AddReviewAsync(int userId, int appId, int rating, string comment)
    {
        if (rating < 1 || rating > 5)
            throw new Exception("Rating must be between 1 and 5");

        var hasPurchased = await _purchaseRepository.HasUserPurchasedAppAsync(userId, appId);
        if (!hasPurchased)
            throw new Exception("User must purchase app before reviewing");

        var review = new Review
        {
            UserId = userId,
            AppId = appId,
            Rating = rating,
            Comment = comment,
            ReviewedAt = DateTime.UtcNow
        };

        await _reviewRepository.AddAsync(review);
        await UpdateAppRatingAsync(appId);
        return review;
    }

    private async Task UpdateAppRatingAsync(int appId)
    {
        var reviews = await _reviewRepository.GetByAppIdAsync(appId);
        var app = await _appRepository.GetByIdAsync(appId);

        if (app != null && reviews.Any())
        {
            app.AverageRating = (decimal)reviews.Average(r => r.Rating);
            app.TotalReviews = reviews.Count;
            await _appRepository.UpdateAsync(app);
        }
    }

    public async Task<List<Review>> GetAppReviewsAsync(int appId)
    {
        return await _reviewRepository.GetByAppIdAsync(appId);
    }
}
