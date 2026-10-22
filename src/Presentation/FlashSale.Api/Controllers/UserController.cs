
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
    public class UserController : ControllerBase
    {
        private readonly ILogger<UserController> _logger;
        private readonly IMapper _mapper;
        private readonly UserApplication _userApplication;

        public UserController(
            ILogger<UserController> logger,
            IMapper mapper,
            UserApplication userApplication
        )
        {
            _logger = logger;
            _mapper = mapper;
            _userApplication = userApplication;
        }

        [HttpPost]
        public async Task<IActionResult> AddUser()
        {
            var sw = Stopwatch.StartNew();
            var count = await _userApplication.AddUserAsync();
            sw.Stop();

            _logger.LogInformation("建立 {Count} 筆 user，耗時 {Ms} ms，{Rate:F0} 筆/秒",
                count, sw.ElapsedMilliseconds, count / sw.Elapsed.TotalSeconds);
            return Ok(new { count, elapsedMs = sw.ElapsedMilliseconds });
        }

        /// <param name="includeUsers">是否回傳 user 清單；資料量大時序列化會很慢，預設只回傳筆數與耗時</param>
        [HttpGet("keyset")]
        public Task<ActionResult<GetAllUserResponse>> GetAllUsersByKeyset([FromQuery] bool includeUsers = false)
            => MeasureAsync("keyset", _userApplication.GetAllUsersByKeysetAsync, includeUsers);

        [HttpGet("offset")]
        public Task<ActionResult<GetAllUserResponse>> GetAllUsersByOffset([FromQuery] bool includeUsers = false)
            => MeasureAsync("offset", _userApplication.GetAllUsersByOffsetAsync, includeUsers);

        [HttpGet("slow")]
        public Task<ActionResult<GetAllUserResponse>> GetAllUsersBySlowCase([FromQuery] bool includeUsers = false)
            => MeasureAsync("slow", _userApplication.GetAllUsersBySlowCaseAsync, includeUsers);

        private async Task<ActionResult<GetAllUserResponse>> MeasureAsync(
            string method,
            Func<Task<GetAllUserResponseDto>> query,
            bool includeUsers)
        {
            var sw = Stopwatch.StartNew();
            var dto = await query();
            sw.Stop();

            _logger.LogInformation("[{Method}] 查詢 {Count:N0} 筆 user，耗時 {Ms} ms",
                method, dto.Users.Count, sw.ElapsedMilliseconds);

            return new GetAllUserResponse()
            {
                Method = method,
                Count = dto.Users.Count,
                ElapsedMs = sw.ElapsedMilliseconds,
                Users = includeUsers ? _mapper.Map<List<UserResponse>>(dto.Users) : []
            };
        }
    }
}