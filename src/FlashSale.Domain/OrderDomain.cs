using FlashSale.Domain.Entities;
using FlashSale.Domain.Enums;
using FlashSale.Domain.IRepositories;
using FlashSale.Domain.Models;

namespace FlashSale.Domain
{
    public class OrderDomain
    {
        private readonly IOrderRepository _orderRepository;

        public OrderDomain
        (
            IOrderRepository orderRepository
        )
        {
            _orderRepository = orderRepository;
        }

        public async Task<FlashSaleDetail?> FlashSaleAsync(OrderEntity entity)
        {
            entity.Quantity = 1;
            entity.Status = OrderStatusEnum.Pending;
            return await _orderRepository.FlashSaleAsync(entity);
        }
    }
}