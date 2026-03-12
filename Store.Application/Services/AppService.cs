using Store.Application.Interfaces;
using Store.Domain.Entities;

namespace Store.Application.Services;

public class AppService
{
    private readonly IAppRepository _appRepository;
    private readonly IDeveloperRepository _developerRepository;

    public AppService(IAppRepository appRepository, IDeveloperRepository developerRepository)
    {
        _appRepository = appRepository;
        _developerRepository = developerRepository;
    }

    public async Task<App> PublishAppAsync(string name, string category, decimal price, int developerId)
    {
        var developer = await _developerRepository.GetByIdAsync(developerId);
        if (developer == null)
            throw new Exception("Developer not found");

        var app = new App
        {
            Name = name,
            Category = category,
            Price = price,
            DeveloperId = developerId,
            PublishedAt = DateTime.UtcNow,
            IsFeatured = false,
            DiscountPercentage = 0
        };

        await _appRepository.AddAsync(app);
        return app;
    }

    public async Task UpdateAppPriceAsync(int appId, decimal newPrice)
    {
        var app = await _appRepository.GetByIdAsync(appId);
        if (app == null)
            throw new Exception("App not found");

        app.Price = newPrice;
        await _appRepository.UpdateAsync(app);
    }

    public async Task FeatureAppAsync(int appId)
    {
        var app = await _appRepository.GetByIdAsync(appId);
        if (app == null)
            throw new Exception("App not found");

        app.IsFeatured = true;
        await _appRepository.UpdateAsync(app);
    }

    public async Task ApplyFridayDiscountAsync()
    {
        if (DateTime.UtcNow.DayOfWeek != DayOfWeek.Friday)
            return;

        var apps = await _appRepository.GetAllAsync();
        var eligibleApps = apps.Where(a => a.Price > 10).ToList();

        foreach (var app in eligibleApps)
        {
            app.DiscountPercentage = 20;
            await _appRepository.UpdateAsync(app);
        }
    }

    public async Task<List<App>> GetTopRatedAppsAsync(int count = 10)
    {
        return await _appRepository.GetTopRatedAsync(count);
    }

    public async Task<List<App>> GetAppsOnSaleAsync()
    {
        return await _appRepository.GetAppsOnSaleAsync();
    }

    public async Task<List<App>> GetFeaturedAppsAsync()
    {
        return await _appRepository.GetFeaturedAsync();
    }
}
