using Microsoft.AspNetCore.Identity;
using SMS.Domain.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Infrastructure.Identity
{
    public class ApplicationUserManager
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ApplicationUserManager(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        // 👤 Create User
        public async Task<IdentityResult> CreateUserAsync(ApplicationUser user, string password)
        {
            user.CreatedOn = DateTime.UtcNow;
            user.IsActive = true;

            return await _userManager.CreateAsync(user, password);
        }

        // 🔐 Validate Password
        public async Task<bool> CheckPasswordAsync(ApplicationUser user, string password)
        {
            return await _userManager.CheckPasswordAsync(user, password);
        }

        // 👥 Assign Role
        public async Task<IdentityResult> AssignRoleAsync(ApplicationUser user, string role)
        {
            return await _userManager.AddToRoleAsync(user, role);
        }

        // 📌 Get Roles
        public async Task<IList<string>> GetRolesAsync(ApplicationUser user)
        {
            return await _userManager.GetRolesAsync(user);
        }

        // 🔍 Find User
        public async Task<ApplicationUser?> FindByUsernameAsync(string username)
        {
            return await _userManager.FindByNameAsync(username);
        }

        // 🚫 Disable User
        public async Task DisableUserAsync(ApplicationUser user)
        {
            user.IsActive = false;
            await _userManager.UpdateAsync(user);
        }
    }
}
