using AutoMapper;
using FlashSale.Api.Contracts;
using FlashSale.Application.Dtos;

namespace FlashSale.Api.Mappings
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<SetRedisWarmUpRequest, SetRedisWarmUpDto>();
            CreateMap<GetStockCacheResponseDto, GetStockCacheResponse>();
        }
    }
}