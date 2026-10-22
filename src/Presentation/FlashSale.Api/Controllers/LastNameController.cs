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
    public class LastNameController : ControllerBase
    {
        private readonly ILogger<LastNameController> _logger;
        private readonly IMapper _mapper;
        private readonly LastNameApplication _lastNameApplication;

        public LastNameController(
            ILogger<LastNameController> logger,
            IMapper mapper,
            LastNameApplication lastNameApplication
        )
        {
            _logger = logger;
            _mapper = mapper;
            _lastNameApplication = lastNameApplication;
        }

        [HttpPost]
        public async Task AddLastName(List<AddLastNameRequest> request)
        {
            var dtos = _mapper.Map<List<AddLastNameRequestDto>>(request);
            var sw = Stopwatch.StartNew();
            await _lastNameApplication.InsertLastNameAsync(dtos);
            sw.Stop();

            _logger.LogInformation("匯入 {Count} 筆，耗時 {Ms} ms，{Rate:F0} 筆/秒",
                request.Count, sw.ElapsedMilliseconds, request.Count / sw.Elapsed.TotalSeconds);

        }
    }
}