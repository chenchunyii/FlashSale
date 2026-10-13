using FlashSale.Domain.Entities;

namespace FlashSale.Domain.IRepositories
{
    public interface ILastNameRepository
    {
        Task AddLastName(List<LastNameEntity> entities);
    }
}