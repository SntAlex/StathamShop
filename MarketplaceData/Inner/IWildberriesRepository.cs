using MarketplaceData.Inner.ModelsWildberries;
using Refit;

namespace MarketplaceData.Inner;

public interface IWildberriesRepository
{
    [Get("/api/v3/orders/new")]
    Task<OrderList> GetOrderAsync([Header("Authorization")] string authorization);
    [Post("/api/v3/supplies")]
    Task<CreateSupplyResponse> CreateSupplyAsync([Header("Authorization")] string authorization, [Body] CreateSupplyRequest supplyName);
    [Get("/api/v3/supplies")]
    Task<SupplyList> GetSuppliesAsync([Header("Authorization")] string authorization, [Query] int limit, [Query] long next);
    [Patch("/api/v3/supplies/{supplyId}/orders/{orderId}")]
    Task AddOrderToSupplyAsync([Header("Authorization")] string authorization, [AliasAs("supplyId")] string supplyId, [AliasAs("orderId")] long orderId);
}