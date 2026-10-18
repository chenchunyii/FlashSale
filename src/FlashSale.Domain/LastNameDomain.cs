using FlashSale.Domain.Entities;
using FlashSale.Domain.IRepositories;

namespace FlashSale.Domain
{
    public class LastNameDomain
    {
        private readonly ILastNameRepository _lastNameRepository;
        public LastNameDomain(
            ILastNameRepository lastNameRepository
        )
        {
            _lastNameRepository = lastNameRepository;
        }

        public async Task AddLastName(List<LastNameEntity> eneities)
        {
            if (eneities.Count == 0) return;

            var distinct = eneities.DistinctBy(e => e.Name).ToList();

            await _lastNameRepository.AddLastNameAsync(distinct);
        }
    }
}