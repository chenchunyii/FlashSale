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

        public async Task<IReadOnlyList<FirstNameEntity>> GetAllBySlowCaseAsync()
        {
            return await _firstNameRepository.GetAllBySlowCaseAsync();
        }

        public async Task<IReadOnlyList<FirstNameEntity>> GetAllByOffsetAsync()
        {
            var results = new List<FirstNameEntity>();
            var offset = 0;
            var limit = 1000;
            while (true)
            {
                var data = await _firstNameRepository.GetPageByOffsetAsync(offset, limit);
                offset += limit;
                results.AddRange(data);
                if (data.Count < limit) return results;
            }
        }

        public async Task<IReadOnlyList<FirstNameEntity>> GetAllByKeysetAsync()
        {
            var results = new List<FirstNameEntity>();
            long lastId = 0;
            var limit = 1000;
            while (true)
            {
                var data = await _firstNameRepository.GetPageByKeysetAsync(lastId, limit);
                results.AddRange(data);
                if (data.Count < limit) return results;
                lastId = data[^1].Id;
            }
        }

        public async Task<IReadOnlyList<FirstNameEntity>> GetAllByUnbufferedAsync()
        {
            throw new Exception("This method not support.");
        }
    }
}