using AutoMapper;
using FlashSale.Api.Contracts;
using FlashSale.Application;
using FlashSale.Application.Dtos;
using FlashSale.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace FlashSale.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly ILogger<OrderController> _logger;
        private readonly IMapper _mapper;
        private readonly OrderApplication _orderApplication;

        public OrderController
        (
            ILogger<OrderController> logger,
            IMapper mapper,
            OrderApplication orderApplication
        )
        {
            _logger = logger;
            _mapper = mapper;
            _orderApplication = orderApplication;
        }

        [HttpPost]
        public async Task<IActionResult> FlashSale(FlashSaleRequest request)
        {
            var dto = _mapper.Map<FlashSaleRequestDto>(request);
            var response = await _orderApplication.FlashSaleAsync(dto);
            if (response.Status == OrderStatusEnum.Cancel)
                return Conflict("商品已售完");
            var result = _mapper.Map<FlashSaleResponse>(response);
            return Accepted(result);
        }
    }
}