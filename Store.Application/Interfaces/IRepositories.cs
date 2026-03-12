using Store.Domain.Entities;

namespace Store.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task AddAsync(User user);
}

public interface IDeveloperRepository
{
    Task<Developer?> GetByIdAsync(int id);
    Task AddAsync(Developer developer);
}

public interface IAppRepository
{
    Task<App?> GetByIdAsync(int id);
    Task<List<App>> GetAllAsync();
    Task<List<App>> GetByDeveloperIdAsync(int developerId);
    Task<List<App>> GetFeaturedAsync();
    Task<List<App>> GetTopRatedAsync(int count);
    Task<List<App>> GetAppsOnSaleAsync();
    Task AddAsync(App app);
    Task UpdateAsync(App app);
}

public interface IPurchaseRepository
{
    Task<Purchase?> GetByIdAsync(int id);
    Task<List<Purchase>> GetByUserIdAsync(int userId);
    Task<bool> HasUserPurchasedAppAsync(int userId, int appId);
    Task AddAsync(Purchase purchase);
    Task UpdateAsync(Purchase purchase);
}

public interface IReviewRepository
{
    Task<List<Review>> GetByAppIdAsync(int appId);
    Task AddAsync(Review review);
}
