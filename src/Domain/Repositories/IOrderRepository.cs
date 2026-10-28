using FlashSale.Domain.Entities;
using FlashSale.Domain.Enums;
using FlashSale.Domain.Models;

namespace FlashSale.Domain.Repositories
{
    public interface IOrderRepository
    {
        Task<CreateOrderResultEnum> CreateFlashSaleOrderAsync(OrderEntity entity, CancellationToken cancellationToken);
        Task<FlashSaleDetail> GetOrderDetailAsync(long orderId, CancellationToken ct);
    }
}