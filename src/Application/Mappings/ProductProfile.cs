using AutoMapper;
using FlashSale.Application.Dtos;
using FlashSale.Domain.Entities;
using FlashSale.Domain.Models;

namespace FlashSale.Application.Mappings
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<SetRedisWarmUpDto, ProductEntity>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ProductId));
            CreateMap<StockCacheDetail, GetStockCacheResponseDto>();
        }
    }
}