using AutoMapper;
using FlashSale.Application.Dtos;
using FlashSale.Domain;
using FlashSale.Domain.Entities;

namespace FlashSale.Application
{
    public class ProductApplication
    {
        private readonly IMapper _mapper;
        private readonly ProductDomain _productDomain;

        public ProductApplication
        (
            IMapper mapper,
            ProductDomain productDomain
        )
        {
            _mapper = mapper;
            _productDomain = productDomain;
        }

        public async Task<List<GetStockCacheResponseDto?>> SetRedisWarmUpAsync(List<SetRedisWarmUpDto> dtos)
        {
            var entities = _mapper.Map<List<ProductEntity>>(dtos);
            var results = await _productDomain.WarmUpAsync(entities);
            return _mapper.Map<List<GetStockCacheResponseDto?>>(results);
        }

        public async Task<GetStockCacheResponseDto?> GetStockCacheDetailAsync(long productId)
        {
            var result = await _productDomain.GetStockCacheDetailAsync(productId);
            return _mapper.Map<GetStockCacheResponseDto?>(result);
        }
    }
}