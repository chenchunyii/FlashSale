using AutoMapper;
using FlashSale.Application.Dtos;
using FlashSale.Domain.Entities;

namespace FlashSale.Application.Mappings
{
    public class LastNameProfile : Profile
    {
        public LastNameProfile()
        {
            CreateMap<AddLastNameRequestDto, LastNameEntity>();
        }
    }
}