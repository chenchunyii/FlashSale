using FlashSale.Domain.Entities;
using FlashSale.Domain.Models;

namespace FlashSale.Domain.Repositories
{
    public interface IOrderRepository
    {
        Task<long?> CreateFlashSaleOrderAsync(OrderEntity entity, CancellationToken cancellationToken);
        Task<FlashSaleDetail> GetOrderDetailAsync(long orderId, CancellationToken ct);
    }
}