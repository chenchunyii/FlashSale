using AutoMapper;
using FlashSale.Api.Contracts;
using FlashSale.Application.Dtos;

namespace FlashSale.Api.Mappings
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<AddUserRequest, AddUserRequestDto>();
            CreateMap<UserDto, UserResponse>();
        }
    }
}