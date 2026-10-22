using AutoMapper;
using FlashSale.Application.Dtos;
using FlashSale.Domain.Entities;

namespace FlashSale.Application.Mappings
{
    public class FirstNameProfile : Profile
    {
        public FirstNameProfile()
        {
            CreateMap<AddFirstNameRequestDto, FirstNameEntity>();
            CreateMap<FirstNameEntity, FirstNameDto>();
        }

    }
}