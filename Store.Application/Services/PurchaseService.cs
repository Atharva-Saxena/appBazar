using Store.Application.Interfaces;
using Store.Domain.Entities;

namespace Store.Application.Services;

public class PurchaseService
{
    private readonly IPurchaseRepository _purchaseRepository;
    private readonly IAppRepository _appRepository;
    private readonly IUserRepository _userRepository;

    public PurchaseService(IPurchaseRepository purchaseRepository, IAppRepository appRepository, IUserRepository userRepository)
    {
        _purchaseRepository = purchaseRepository;
        _appRepository = appRepository;
        _userRepository = userRepository;
    }

    public async Task<Purchase> PurchaseAppAsync(int userId, int appId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            throw new Exception("User not found");

        var app = await _appRepository.GetByIdAsync(appId);
        if (app == null)
            throw new Exception("App not found");

        var alreadyPurchased = await _purchaseRepository.HasUserPurchasedAppAsync(userId, appId);
        if (alreadyPurchased)
            throw new Exception("App already purchased");

        var finalPrice = app.Price * (1 - app.DiscountPercentage / 100);

        var purchase = new Purchase
        {
            UserId = userId,
            AppId = appId,
            PricePaid = finalPrice,
            PurchasedAt = DateTime.UtcNow,
            IsRefunded = false
        };

        await _purchaseRepository.AddAsync(purchase);
        return purchase;
    }

    public async Task RefundPurchaseAsync(int purchaseId)
    {
        var purchase = await _purchaseRepository.GetByIdAsync(purchaseId);
        if (purchase == null)
            throw new Exception("Purchase not found");

        if (purchase.IsRefunded)
            throw new Exception("Already refunded");

        var daysSincePurchase = (DateTime.UtcNow - purchase.PurchasedAt).TotalDays;
        if (daysSincePurchase > 14)
            throw new Exception("Refund period expired (14 days)");

        purchase.IsRefunded = true;
        await _purchaseRepository.UpdateAsync(purchase);
    }

    public async Task<List<Purchase>> GetPurchaseHistoryAsync(int userId)
    {
        return await _purchaseRepository.GetByUserIdAsync(userId);
    }
}
