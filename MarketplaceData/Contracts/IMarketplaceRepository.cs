using MarketplaceData.Models;

namespace MarketplaceData.Contracts;

public interface IMarketplaceRepository
{
    public Task<bool> IsTokenValid(string token);
    public Task<List<Order>> GetOrdersAsync(string token);
    public Task<List<Supply>> GetSuppliesAsync(string token);
}