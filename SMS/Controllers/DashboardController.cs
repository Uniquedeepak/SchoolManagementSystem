using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Services;
using SMS.Shared.Constants;

namespace SMS.API.Controllers
{
    [Authorize(Roles = Roles.Principal + "," + Roles.Admin)]
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly DashboardService _service;

        public DashboardController(DashboardService service)
        {
            _service = service;
        }

        [HttpGet("monthly-collection")]
        public async Task<IActionResult> Monthly(int month, int year)
        {
            var result = await _service.GetMonthlyCollectionAsync(month, year);
            return Ok(result);
        }

        [HttpGet("defaulters")]
        public async Task<IActionResult> Defaulters()
        {
            var result = await _service.GetDefaultersCountAsync();
            return Ok(result);
        }

        [HttpGet("trend")]
        public async Task<IActionResult> Trend()
        {
            var result = await _service.GetMonthlyTrendAsync();
            return Ok(result);
        }

        [HttpGet("outstanding")]
        public async Task<IActionResult> Outstanding()
        {
            var result = await _service.GetTotalOutstandingAsync();
            return Ok(result);
        }
    }
}