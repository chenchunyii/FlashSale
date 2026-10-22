using FlashSale.Domain.Entities;
using FlashSale.Domain.Models;
using FlashSale.Domain.Repositories;
using StackExchange.Redis;

namespace FlashSale.Infrastructure.Repositories
{
    public class StockCacheRepository : IStockCacheRepository
    {
        private readonly IDatabase _db;
        private static string Key(long id) => $"stock:{id}";

        public StockCacheRepository
        (
            IConnectionMultiplexer redis
        )
        {
            _db = redis.GetDatabase();
        }

        public async Task<List<StockCacheDetail?>> WarmUpAsync(List<ProductEntity> entities)
        {
            var batch = _db.CreateBatch();
            var tasks = entities.Select(
                        e => batch.StringSetAsync(Key(e.Id), e.Stock)
                    ).ToList();
            batch.Execute();
            await Task.WhenAll(tasks);
            var results = new List<StockCacheDetail?>();
            foreach (var entity in entities)
            {
                var data = await GetStockCacheDetailAsync(entity.Id);
                results.Add(data);
            }
            return results;
        }

        public async Task<StockCacheDetail?> GetStockCacheDetailAsync(long productId)
        {
            var data = await _db.StringGetAsync(Key(productId));
            if (data.IsNull) return null;

            return new StockCacheDetail
            {
                ProductId = productId,
                Stock = (int)data
            };
        }

        public async Task IncreaseStockAsync(long ProductId, int quantity)
        {
            await _db.StringIncrementAsync(Key(ProductId), quantity);
        }

        public async Task<bool> TryDecreaseStockAsync(long productId, int queantity)
        {
            var stock = await _db.StringDecrementAsync(Key(productId), queantity);
            if (stock >= 0) return true;
            await _db.StringIncrementAsync(Key(productId), queantity);
            return false;
        }
    }
}