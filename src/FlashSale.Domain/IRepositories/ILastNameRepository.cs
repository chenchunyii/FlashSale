using FlashSale.Domain.Entities;

namespace FlashSale.Domain.IRepositories
{
    public interface ILastNameRepository
    {
        Task AddLastNameAsync(List<LastNameEntity> entities);
        Task<IReadOnlyList<LastNameEntity>> GetAllByKeysetAsync(long id, int limit);
    }
}