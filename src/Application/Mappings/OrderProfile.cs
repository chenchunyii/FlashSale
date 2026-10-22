using AutoMapper;
using FlashSale.Application.Dtos;
using FlashSale.Domain.Entities;
using FlashSale.Domain.Models;

namespace FlashSale.Application.Mappings
{
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            CreateMap<FlashSaleRequestDto, OrderEntity>();
            CreateMap<FlashSaleDetail, FlashSaleResponseDto>();
        }
    }
}