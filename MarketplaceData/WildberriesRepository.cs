using MarketplaceData.Contracts;
using MarketplaceData.Inner;
using MarketplaceData.Models;
using Refit;

namespace MarketplaceData;

public class WildberriesRepository : IMarketplaceRepository
{
    private readonly IWildberriesRepository _wildberriesRepository = RestService.For<IWildberriesRepository>("https://marketplace-api.wildberries.ru");

    public async Task<bool> IsTokenValid(string token)
    {
        try
        {
            await Task.Delay(300);
            await _wildberriesRepository.GetOrderAsync(token);
            return true;
        }
        catch (Exception e)
        {
            return false;
        }
    }

    public Task<List<Order>> GetOrdersAsync(string token)
    {
        throw new NotImplementedException();
    }

    public Task<List<Supply>> GetSuppliesAsync(string token)
    {
        throw new NotImplementedException();
    }
}