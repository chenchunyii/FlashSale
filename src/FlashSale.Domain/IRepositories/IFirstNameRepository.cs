using FlashSale.Domain.Entities;

namespace FlashSale.Domain.IRepositories
{
    public interface IFirstNameRepository
    {
        Task InsertAsync(List<FirstNameEntity> entities);
        Task InsertOneByOneAsync(List<FirstNameEntity> entities);
        Task<long> GetFirstNameCountAsync();
        Task<IReadOnlyList<FirstNameEntity>> GetPageByOffsetAsync(long offset, int limit);
        Task<IReadOnlyList<FirstNameEntity>> GetPageByKeysetAsync(long id, int limit);
        IAsyncEnumerable<FirstNameEntity> GetAllByUnbufferedAsync();
        Task<IReadOnlyList<FirstNameEntity>> GetAllBySlowCaseAsync();
    }
}