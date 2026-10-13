using FlashSale.Domain.Entities;

namespace FlashSale.Domain.IRepositories
{
    public interface IFirstNameRepository
    {
        Task InsertAsync(List<FirstNameEntity> entities);
        Task InsertOneByOneAsync(List<FirstNameEntity> entities);
        Task<IEnumerable<FirstNameEntity>> GetAllAsync();
    }
}