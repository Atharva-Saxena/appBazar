using Microsoft.EntityFrameworkCore;
using Store.Application.Interfaces;
using Store.Domain.Entities;
using Store.Infrastructure.Data;

namespace Store.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task AddAsync(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }
}

public class DeveloperRepository : IDeveloperRepository
{
    private readonly AppDbContext _context;

    public DeveloperRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Developer?> GetByIdAsync(int id)
    {
        return await _context.Developers.FindAsync(id);
    }

    public async Task AddAsync(Developer developer)
    {
        await _context.Developers.AddAsync(developer);
        await _context.SaveChangesAsync();
    }
}

public class AppRepository : IAppRepository
{
    private readonly AppDbContext _context;

    public AppRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<App?> GetByIdAsync(int id)
    {
        return await _context.Apps.FindAsync(id);
    }

    public async Task<List<App>> GetAllAsync()
    {
        return await _context.Apps.ToListAsync();
    }

    public async Task<List<App>> GetByDeveloperIdAsync(int developerId)
    {
        return await _context.Apps.Where(a => a.DeveloperId == developerId).ToListAsync();
    }

    public async Task<List<App>> GetFeaturedAsync()
    {
        return await _context.Apps.Where(a => a.IsFeatured).ToListAsync();
    }

    public async Task<List<App>> GetTopRatedAsync(int count)
    {
        return await _context.Apps
            .OrderByDescending(a => a.AverageRating)
            .Take(count)
            .ToListAsync();
    }

    public async Task<List<App>> GetAppsOnSaleAsync()
    {
        return await _context.Apps.Where(a => a.DiscountPercentage > 0).ToListAsync();
    }

    public async Task AddAsync(App app)
    {
        await _context.Apps.AddAsync(app);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(App app)
    {
        _context.Apps.Update(app);
        await _context.SaveChangesAsync();
    }
}

public class PurchaseRepository : IPurchaseRepository
{
    private readonly AppDbContext _context;

    public PurchaseRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Purchase?> GetByIdAsync(int id)
    {
        return await _context.Purchases.FindAsync(id);
    }

    public async Task<List<Purchase>> GetByUserIdAsync(int userId)
    {
        return await _context.Purchases.Where(p => p.UserId == userId).ToListAsync();
    }

    public async Task<bool> HasUserPurchasedAppAsync(int userId, int appId)
    {
        return await _context.Purchases.AnyAsync(p => p.UserId == userId && p.AppId == appId && !p.IsRefunded);
    }

    public async Task AddAsync(Purchase purchase)
    {
        await _context.Purchases.AddAsync(purchase);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Purchase purchase)
    {
        _context.Purchases.Update(purchase);
        await _context.SaveChangesAsync();
    }
}

public class ReviewRepository : IReviewRepository
{
    private readonly AppDbContext _context;

    public ReviewRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Review>> GetByAppIdAsync(int appId)
    {
        return await _context.Reviews.Where(r => r.AppId == appId).ToListAsync();
    }

    public async Task AddAsync(Review review)
    {
        await _context.Reviews.AddAsync(review);
        await _context.SaveChangesAsync();
    }
}
