using AutoMapper;
using FlashSale.Api.Contracts;
using FlashSale.Application;
using FlashSale.Application.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace FlashSale.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly ILogger<ProductController> _logger;
        private readonly IMapper _mapper;
        private readonly ProductApplication _productApplication;

        public ProductController
        (
            ILogger<ProductController> logger,
            IMapper mapper,
            ProductApplication productApplication
        )
        {
            _logger = logger;
            _mapper = mapper;
            _productApplication = productApplication;
        }

        [HttpPost("redis")]
        public async Task<IActionResult> SetRedisWarmUp(List<SetRedisWarmUpRequest> requests)
        {
            if (requests is null || requests.Count == 0) return Ok(null);

            var dtos = _mapper.Map<List<SetRedisWarmUpDto>>(requests);
            var result = await _productApplication.SetRedisWarmUpAsync(dtos);
            return Ok(result);
        }

        [HttpGet("redis/{productId}")]
        public async Task<IActionResult> GetStockCacheDetail(long productId)
        {
            var response = await _productApplication.GetStockCacheDetailAsync(productId);
            if (response is null)
                return NotFound("商品尚未預熱");
            var result = _mapper.Map<GetStockCacheResponse>(response);
            return Ok(result);
        }
    }
}