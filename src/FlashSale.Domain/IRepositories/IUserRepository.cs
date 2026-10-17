using FlashSale.Domain.Entities;

namespace FlashSale.Domain.IRepositories
{
    public interface IUserRepository
    {
        Task<int> AddUserAsync(List<UserEntity> entities);
        Task<IReadOnlyList<UserEntity>> GetAllUsersByKeysetAsync(long id, int limit);
        Task<IReadOnlyList<UserEntity>> GetAllUsersByOffsetAsync(int offset, int limit);
        Task<IReadOnlyList<UserEntity>> GetAllUsersBySlowCaseAsync();
    }
}