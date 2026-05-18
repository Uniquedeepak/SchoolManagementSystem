using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMS.Infrastructure.Identity;

namespace SMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly ApplicationRoleManager _roleManager;

        public RoleController(ApplicationRoleManager roleManager)
        {
            _roleManager = roleManager;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateRole(string role)
        {
            var result = await _roleManager.CreateRoleAsync(role);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok("Role Created");
        }
    }
}
