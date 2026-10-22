using FlashSale.Domain.Entities;
using FlashSale.Domain.Models;

namespace FlashSale.Domain.Repositories
{
    public interface IStockCacheRepository
    {
        Task<List<StockCacheDetail?>> WarmUpAsync(List<ProductEntity> entities);
        Task<StockCacheDetail?> GetStockCacheDetailAsync(long productId);
        Task IncreaseStockAsync(long ProductId, int quantity);
        Task<bool> TryDecreaseStockAsync(long productId, int quantity);
    }
}