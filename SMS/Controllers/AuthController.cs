using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SMS.API.Services;
using SMS.Application.DTOs.Auth;
using SMS.Domain.Entities.Identity;
using SMS.Infrastructure.Identity;

namespace SMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationUserManager _userManager;
        private readonly JwtService _jwtService;

        public AuthController(
            ApplicationUserManager userManager,
            JwtService jwtService)
        {
            _userManager = userManager;
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _userManager.FindByUsernameAsync(dto.Username);

            if (user == null)
                return Unauthorized("Invalid username or password");

            var isValid = await _userManager.CheckPasswordAsync(user, dto.Password);

            if (!isValid)
                return Unauthorized("Invalid username or password");

            if (!user.IsActive)
                return Unauthorized("User is inactive");

            var roles = await _userManager.GetRolesAsync(user);

            var token = _jwtService.GenerateToken(user, roles);

            var response = new LoginResponseDto
            {
                Token = token,
                Expiration = DateTime.UtcNow.AddMinutes(60),
                Username = user.UserName,
                FullName = user.FullName,
                Roles = roles
            };

            return Ok(response);
        }
    }
}
