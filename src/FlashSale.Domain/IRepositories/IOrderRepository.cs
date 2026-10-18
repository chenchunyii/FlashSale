using FlashSale.Domain.Entities;
using FlashSale.Domain.Models;

namespace FlashSale.Domain.IRepositories
{
    public interface IOrderRepository
    {
        Task<FlashSaleDetail?> FlashSaleAsync(OrderEntity entity);
    }
}