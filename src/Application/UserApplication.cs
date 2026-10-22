using AutoMapper;
using FlashSale.Application.Dtos;
using FlashSale.Domain;
using FlashSale.Domain.Entities;

namespace FlashSale.Application
{
    public class UserApplication
    {
        private readonly IMapper _mapper;
        private readonly UserDomain _userDomain;

        public UserApplication(
            IMapper mapper,
            UserDomain userDomain
        )
        {
            _mapper = mapper;
            _userDomain = userDomain;
        }

        public async Task<long> AddUserAsync()
        {
            return await _userDomain.CreateUserInfoAsync();
        }

        public async Task<GetAllUserResponseDto> GetAllUsersByKeysetAsync()
        {
            var users = await _userDomain.GetAllUserByKeysetAsync();
            return ToResponseDto(users);
        }

        public async Task<GetAllUserResponseDto> GetAllUsersByOffsetAsync()
        {
            var users = await _userDomain.GetAllUsersByOffsetAsync();
            return ToResponseDto(users);
        }

        public async Task<GetAllUserResponseDto> GetAllUsersBySlowCaseAsync()
        {
            var users = await _userDomain.GetAllUsersBySlowCaseAsync();
            return ToResponseDto(users);
        }

        private GetAllUserResponseDto ToResponseDto(IReadOnlyList<UserEntity> users)
        {
            return new GetAllUserResponseDto()
            {
                Users = _mapper.Map<List<UserDto>>(users)
            };
        }
    }
}