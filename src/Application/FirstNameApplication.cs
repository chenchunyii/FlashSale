using AutoMapper;
using FlashSale.Application.Dtos;
using FlashSale.Domain;
using FlashSale.Domain.Entities;

namespace FlashSale.Application
{
    public class FirstNameApplication
    {
        private readonly IMapper _mapper;
        private readonly FirstNameDomain _firstNameDomain;
        public FirstNameApplication(
            IMapper mapper,
            FirstNameDomain firstNameDomain
        )
        {
            _mapper = mapper;
            _firstNameDomain = firstNameDomain;
        }

        public async Task InsertAsync(List<AddFirstNameRequestDto> requestDtos)
        {
            var entities = _mapper.Map<List<FirstNameEntity>>(requestDtos);
            await _firstNameDomain.AddFirstName(entities);
        }

        public async Task<GetAllFirstNameResponseDto> GetAllAsync()
        {
            var names = await _firstNameDomain.GetAllByKeysetAsync();

            return new GetAllFirstNameResponseDto()
            {
                Names = _mapper.Map<List<FirstNameDto>>(names)
            };
        }
    }
}