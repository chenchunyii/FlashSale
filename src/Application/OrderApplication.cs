using AutoMapper;
using FlashSale.Application.Abstractions;
using FlashSale.Application.Dtos;
using FlashSale.Application.Messages;
using FlashSale.Domain;
using FlashSale.Domain.Entities;
using FlashSale.Domain.Enums;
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
        private readonly IEventPublisher _eventPublisher;

        public OrderApplication
        (
            IMapper mapper,
            ILogger<OrderApplication> logger,
            IOrderRepository orderRepository,
            IStockCacheRepository stockCacheRepository,
            OrderDomain orderDomain,
            IEventPublisher eventPublisher
        )
        {
            _mapper = mapper;
            _logger = logger;
            _orderRepository = orderRepository;
            _stockCacheRepository = stockCacheRepository;
            _orderDomain = orderDomain;
            _eventPublisher = eventPublisher;
        }

        public async Task<FlashSaleResponseDto> FlashSaleAsync(FlashSaleRequestDto request)
        {
            OrderEntity entity = _orderDomain.CreateFlashSale(request.UserId, request.ProductId);
            var response = _mapper.Map<FlashSaleResponseDto>(entity);
            var isDecreased = await _stockCacheRepository.TryDecreaseStockAsync(entity.ProductId, entity.Quantity);
            if (!isDecreased)
            {
                response.Status = OrderStatusEnum.Cancel;
                return response;
            }

            var partitionKey = entity.UserId.ToString();
            var message = _mapper.Map<OrderCreatedEvent>(entity);
            message.EventId = Guid.NewGuid();
            response.EventId = message.EventId;

            try
            {
                await _eventPublisher.PublishAsync(partitionKey, message, CancellationToken.None);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kafka 訊息發送失敗 ProductId={ProductId} Quantity={Quantity} UserId={UserId}",
                    entity.ProductId, entity.Quantity, entity.UserId);
                await CompensateStockAsync(message);
                throw;
            }

            return response;
        }

        private async Task CompensateStockAsync(OrderCreatedEvent message)
        {
            try
            {
                await _stockCacheRepository.IncreaseStockAsync(message.ProductId, message.Quantity);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "庫存補償失敗，需要人工補救 ProductId={ProductId} Quantity={Quantity} UserId={UserId}",
                    message.ProductId, message.Quantity, message.UserId);
            }
        }

        public async Task ProcessOrderCreatedAsync(OrderCreatedEvent message, CancellationToken ct)
        {
            var entity = _mapper.Map<OrderEntity>(message);
            entity.Status = OrderStatusEnum.Pending;
            var result = await _orderRepository.CreateFlashSaleOrderAsync(entity, ct);

            switch (result)
            {
                case CreateOrderResultEnum.Created:
                    _logger.LogInformation("成功建立訂單，訂單編號{EventId}", message.EventId);
                    break;
                case CreateOrderResultEnum.Duplicate:
                    _logger.LogDebug("重複建立訂單，訂單編號：{EventId}", entity.EventId);
                    break;
                case CreateOrderResultEnum.OutOfStock:
                    _logger.LogError("Redis 與 DB 庫存對不上，訂單編號：{EventId}", entity.EventId);
                    await CompensateStockAsync(message);
                    break;
            }
        }
    }
}