using System.Diagnostics;
using AutoMapper;
using FlashSale.Api.Contracts;
using FlashSale.Application;
using FlashSale.Application.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace FlashSale.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FirstNameController : ControllerBase
    {
        private readonly ILogger<FirstNameController> _logger;
        private readonly IMapper _mapper;
        private readonly FirstNameApplication _firstNameApplication;

        public FirstNameController(
            ILogger<FirstNameController> logger,
            IMapper mapper,
            FirstNameApplication firstNameApplication)
        {
            _logger = logger;
            _mapper = mapper;
            _firstNameApplication = firstNameApplication;
        }

        [HttpPost]
        public async Task<IActionResult> AddFirstName(List<AddFirstNameRequest> request)
        {
            var dtos = _mapper.Map<List<AddFirstNameRequestDto>>(request);

            var sw = Stopwatch.StartNew();
            await _firstNameApplication.InsertAsync(dtos);
            sw.Stop();

            _logger.LogInformation("匯入 {Count} 筆，耗時 {Ms} ms，{Rate:F0} 筆/秒",
                request.Count, sw.ElapsedMilliseconds, request.Count / sw.Elapsed.TotalSeconds);
            return Ok();
        }

        [HttpGet]
        public async Task<ActionResult<GetAllFirstNameResponse>> GetAllFirstName()
        {
            var sw = Stopwatch.StartNew();
            var response = await _firstNameApplication.GetAllAsync();
            sw.Stop();

            _logger.LogInformation("查詢 {Count} 筆，耗時 {Ms} ms",
                response.Names.Count, sw.ElapsedMilliseconds);

            return new GetAllFirstNameResponse()
            {
                Names = response.Names.Select(r => r.Name).ToList()
            };
        }
    }
}