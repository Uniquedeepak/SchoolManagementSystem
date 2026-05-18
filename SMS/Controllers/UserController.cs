using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMS.Domain.Entities.Identity;
using SMS.Infrastructure.Identity;

namespace SMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly ApplicationUserManager _userManager;

        public UserController(ApplicationUserManager userManager)
        {
            _userManager = userManager;
        }

        [HttpPost("create-admin")]
        public async Task<IActionResult> CreateAdmin()
        {
            var user = new ApplicationUser
            {
                UserName = "admin",
                Email = "admin@school.com",
                FullName = "System Admin"
            };

            var result = await _userManager.CreateUserAsync(user, "Admin@123");

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            await _userManager.AssignRoleAsync(user, "Admin");

            return Ok("Admin Created");
        }
    }
}
