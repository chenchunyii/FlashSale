using AutoMapper;
using FlashSale.Application.Dtos;
using FlashSale.Domain.Entities;

namespace FlashSale.Application.Mappings
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<AddUserRequestDto, UserEntity>();
            CreateMap<UserEntity, UserDto>();
        }
    }
}