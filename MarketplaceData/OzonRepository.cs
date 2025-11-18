using MarketplaceData.Contracts;
using MarketplaceData.Models;

namespace MarketplaceData;

public class OzonRepository : IMarketplaceRepository
{
    public async Task<bool> IsTokenValid(string token)
    {
        return false;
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