using FlashSale.Domain.Entities;
using FlashSale.Domain.IRepositories;

namespace FlashSale.Domain
{
    public class UserDomain
    {
        private readonly IUserRepository _userRepository;
        private readonly ILastNameRepository _lastNameRepository;
        private readonly IFirstNameRepository _firstNameRepository;

        public UserDomain(
            IUserRepository userRepository,
            ILastNameRepository lastNameRepository,
            IFirstNameRepository firstNameRepository
        )
        {
            _userRepository = userRepository;
            _lastNameRepository = lastNameRepository;
            _firstNameRepository = firstNameRepository;
        }

        public async Task<IReadOnlyList<UserEntity>> GetAllUserByKeysetAsync()
        {
            var result = new List<UserEntity>();
            var id = 0L;
            var limit = 1000;
            while (true)
            {
                var data = await _userRepository.GetAllUsersByKeysetAsync(id, limit);
                result.AddRange(data);
                if (data.Count < limit) return result;
                id = data[^1].Id;
            }
        }

        public async Task<IReadOnlyList<UserEntity>> GetAllUsersByOffsetAsync()
        {
            var result = new List<UserEntity>();
            var offset = 0;
            var limit = 1000;
            while (true)
            {
                var data = await _userRepository.GetAllUsersByOffsetAsync(offset, limit);
                result.AddRange(data);
                if (data.Count < limit) return result;
                offset += limit;
            }
        }

        public async Task<IReadOnlyList<UserEntity>> GetAllUsersBySlowCaseAsync()
        {
            return await _userRepository.GetAllUsersBySlowCaseAsync();
        }

        public async Task<long> CreateUserInfoAsync()
        {
            var id = 0L;
            var limit = 1000;
            var lastNames = await GetLastNames(id, limit);
            var firstNames = await GetFirstNames(id, limit);
            return await InsertUserInfoAsync(firstNames, lastNames);
        }

        private async Task<long> InsertUserInfoAsync(
            List<FirstNameEntity> firstNames,
            List<LastNameEntity> lastNames
        )
        {
            long result = 0;
            var now = DateTime.UtcNow.AddHours(8);

            for (int i = 0; i < lastNames.Count; i++)
            {
                var userInfo = new List<UserEntity>();

                for (int j = 0; j < firstNames.Count; j++)
                {
                    var data = new UserEntity();
                    var name = firstNames[j].Name + " " + lastNames[i].Name;
                    var email = $"{firstNames[j].Name}{firstNames[j].Id}{lastNames[i].Name}{lastNames[i].Id}@test.com";
                    data.Name = name;
                    data.Email = email;
                    data.CreatedAt = now;
                    data.UpdatedAt = now;
                    userInfo.Add(data);
                }
                var count = await _userRepository.AddUserAsync(userInfo);
                result += count;
            }
            return result;
        }

        private async Task<List<LastNameEntity>> GetLastNames(long id, int limit)
        {
            var result = new List<LastNameEntity>();
            while (true)
            {
                var data = await _lastNameRepository.GetAllByKeysetAsync(id, limit);
                result.AddRange(data);
                if (data.Count < limit) return result;
                id = data[^1].Id;
            }
        }

        private async Task<List<FirstNameEntity>> GetFirstNames(long id, int limit)
        {
            var result = new List<FirstNameEntity>();
            while (true)
            {
                var data = await _firstNameRepository.GetPageByKeysetAsync(id, limit);
                result.AddRange(data);
                if (data.Count < limit) return result;
                id = data[^1].Id;
            }
        }
    }
}