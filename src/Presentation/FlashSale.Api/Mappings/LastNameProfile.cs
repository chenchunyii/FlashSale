using AutoMapper;
using FlashSale.Api.Contracts;
using FlashSale.Application.Dtos;

namespace FlashSale.Api.Mappings
{
    public class LastNameProfile : Profile
    {
        public LastNameProfile()
        {
            CreateMap<AddLastNameRequest, AddLastNameRequestDto>();
        }
    }
}