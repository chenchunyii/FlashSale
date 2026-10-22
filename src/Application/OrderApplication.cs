using AutoMapper;
using FlashSale.Application.Dtos;
using FlashSale.Domain;
using FlashSale.Domain.Entities;
using FlashSale.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace FlashSale.Application
{
    public class OrderApplication
    {
        private readonly IMapper _mapper;
        private readonly ILogger<OrderApplication> _logger;
        private readonly IOrderRepository _orderRepository;
        private readonly IStockCacheRepository _stockCacheRepository;
        private readonly OrderDomain _orderDomain;

        public OrderApplication
        (
            IMapper mapper,
            ILogger<OrderApplication> logger,
            IOrderRepository orderRepository,
            IStockCacheRepository stockCacheRepository,
            OrderDomain orderDomain
        )
        {
            _mapper = mapper;
            _logger = logger;
            _orderRepository = orderRepository;
            _stockCacheRepository = stockCacheRepository;
            _orderDomain = orderDomain;
        }

        public async Task<FlashSaleResponseDto?> FlashSaleAsync
        (
            FlashSaleRequestDto request,
            CancellationToken ct
        )
        {
            OrderEntity entity = _orderDomain.CreateFlashSale(request.UserId, request.ProductId);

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

            var detail = await _orderRepository.GetOrderDetailAsync(orderId.Value, ct);

            return _mapper.Map<FlashSaleResponseDto>(detail);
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