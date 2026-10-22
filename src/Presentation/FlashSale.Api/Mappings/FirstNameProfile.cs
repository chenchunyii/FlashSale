using AutoMapper;
using FlashSale.Api.Contracts;
using FlashSale.Application.Dtos;

namespace FlashSale.Api.Mappings
{
    public class FirstNameProfile : Profile
    {
        public FirstNameProfile()
        {
            CreateMap<AddFirstNameRequest, AddFirstNameRequestDto>();
        }
    }
}