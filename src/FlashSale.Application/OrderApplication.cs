using AutoMapper;
using FlashSale.Application.Dtos;
using FlashSale.Domain;
using FlashSale.Domain.Entities;

namespace FlashSale.Application
{
    public class OrderApplication
    {
        private readonly IMapper _mapper;
        private readonly OrderDomain _orderDomain;

        public OrderApplication
        (
            IMapper mapper,
            OrderDomain orderDomain
        )
        {
            _mapper = mapper;
            _orderDomain = orderDomain;
        }

        public async Task<FlashSaleResponseDto?> FlashSaleAsync
        (
            FlashSaleRequestDto request,
            CancellationToken ct
        )
        {
            var entity = _mapper.Map<OrderEntity>(request);
            var result = await _orderDomain.FlashSaleAsync(entity, ct);
            return _mapper.Map<FlashSaleResponseDto>(result);
        }
    }
}