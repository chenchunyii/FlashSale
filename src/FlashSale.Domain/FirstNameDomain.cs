using FlashSale.Domain.Entities;
using FlashSale.Domain.IRepositories;

namespace FlashSale.Domain
{
    public class FirstNameDomain
    {
        private readonly IFirstNameRepository _firstNameRepository;
        public FirstNameDomain(
            IFirstNameRepository firstNameRepository
        )
        {
            _firstNameRepository = firstNameRepository;
        }

        public async Task AddFirstName(List<FirstNameEntity> entities)
        {
            if (entities.Count == 0) return;
            List<FirstNameEntity> distinct = entities.DistinctBy(e => e.Name).ToList();

            await _firstNameRepository.InsertAsync(distinct);
        }

        public async Task<List<FirstNameEntity>> GetAllFirstName()
        {
            return (await _firstNameRepository.GetAllAsync()).ToList();
        }
    }
}