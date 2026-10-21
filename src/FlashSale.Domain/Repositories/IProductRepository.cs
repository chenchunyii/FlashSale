using FlashSale.Domain.Entities;

namespace FlashSale.Domain.Repositories
{
    public interface IProductRepository
    {
        Task<List<ProductEntity>> GetProductsAsync(List<long> ids);
    }
}