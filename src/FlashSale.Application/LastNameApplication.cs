using AutoMapper;
using FlashSale.Application.Dtos;
using FlashSale.Domain;
using FlashSale.Domain.Entities;

namespace FlashSale.Application
{
    public class LastNameApplication
    {
        private readonly IMapper _mapper;
        private readonly LastNameDomain _lastNameDoman;

        public LastNameApplication(
            IMapper mapper,
            LastNameDomain lastNameDoman
        )
        {
            _mapper = mapper;
            _lastNameDoman = lastNameDoman;
        }

        public async Task InsertLastNameAsync(List<AddLastNameRequestDto> requestDtos)
        {
            var entities = _mapper.Map<List<LastNameEntity>>(requestDtos);
            await _lastNameDoman.AddLastName(entities);
        }
    }
}