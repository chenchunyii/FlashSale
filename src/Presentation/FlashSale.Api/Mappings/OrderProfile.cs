using AutoMapper;
using FlashSale.Api.Contracts;
using FlashSale.Application.Dtos;

namespace FlashSale.Api.Mappings
{
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            CreateMap<FlashSaleResponseDto, FlashSaleResponse>();
            CreateMap<FlashSaleRequest, FlashSaleRequestDto>();
        }
    }
}