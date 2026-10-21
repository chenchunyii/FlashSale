using AutoMapper;
using FlashSale.Domain.Entities;
using FlashSale.Domain.Models;
using FlashSale.Domain.Repositories;

namespace FlashSale.Domain
{
    public class ProductDomain
    {
        private readonly IStockCacheRepository _redis;
        private readonly IProductRepository _productRepository;

        public ProductDomain
        (
            IStockCacheRepository redis,
            IProductRepository productRepository
        )
        {
            _redis = redis;
            _productRepository = productRepository;
        }

        public async Task<List<StockCacheDetail?>> WarmUpAsync(List<ProductEntity> entities)
        {
            if (entities.Count == 0) return null;
            var ids = entities.Select(e => e.Id).ToList();
            var data = await _productRepository.GetProductsAsync(ids);
            return await _redis.WarmUpAsync(data);
        }

        public async Task<StockCacheDetail?> GetStockCacheDetailAsync(long productId)
        {
            return await _redis.GetStockCacheDetailAsync(productId);
        }
    }
}