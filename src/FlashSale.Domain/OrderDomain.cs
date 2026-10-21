using FlashSale.Domain.Entities;
using FlashSale.Domain.Enums;
using FlashSale.Domain.Repositories;
using FlashSale.Domain.Models;
using Microsoft.Extensions.Logging;

namespace FlashSale.Domain
{
    public class OrderDomain
    {
        private readonly ILogger<OrderDomain> _logger;
        private readonly IOrderRepository _orderRepository;
        private readonly IStockCacheRepository _stockCacheRepository;

        public OrderDomain
        (
            ILogger<OrderDomain> logger,
            IOrderRepository orderRepository,
            IStockCacheRepository stockCacheRepository
        )
        {
            _logger = logger;
            _orderRepository = orderRepository;
            _stockCacheRepository = stockCacheRepository;
        }

        public async Task<FlashSaleDetail?> FlashSaleAsync(OrderEntity entity, CancellationToken ct)
        {
            entity.Quantity = 1;
            entity.Status = OrderStatusEnum.Pending;
            var isDecreased = await _stockCacheRepository.TryDecreaseStockAsync(entity.ProductId, entity.Quantity);
            if (!isDecreased) return null;

            long? orderId;
            try
            {
                orderId = await _orderRepository.CreateFlashSaleOrderAsync(entity, ct);
            }
            catch
            {
                await CompensateStockAsync(entity);
                throw;
            }

            if (orderId is null)
            {
                await CompensateStockAsync(entity);
                return null;
            }

            return await _orderRepository.GetOrderDetailAsync(orderId.Value, ct);
        }

        private async Task CompensateStockAsync(OrderEntity entity)
        {
            try
            {
                await _stockCacheRepository.IncreaseStockAsync(entity.ProductId, entity.Quantity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "庫存補償失敗 ProductId={ProductId} Quantity={Quantity} UserId={UserId}",
                    entity.ProductId, entity.Quantity, entity.UserId);

                // 之後：送進 Kafka 等待重試
            }
        }
    }
}