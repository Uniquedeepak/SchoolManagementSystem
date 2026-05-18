using Microsoft.AspNetCore.Identity;

namespace SMS.Infrastructure.Identity
{
    public class ApplicationRoleManager
    {
        private readonly RoleManager<IdentityRole> _roleManager;

        public ApplicationRoleManager(RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }

        // 🧱 Create Role
        public async Task<IdentityResult> CreateRoleAsync(string roleName)
        {
            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                return await _roleManager.CreateAsync(new IdentityRole(roleName));
            }

            return IdentityResult.Success;
        }

        // 🔍 Check Role Exists
        public async Task<bool> RoleExistsAsync(string roleName)
        {
            return await _roleManager.RoleExistsAsync(roleName);
        }

        // 📋 Get All Roles
        public IEnumerable<IdentityRole> GetAllRoles()
        {
            return _roleManager.Roles.ToList();
        }

        // ❌ Delete Role (use carefully)
        public async Task<IdentityResult> DeleteRoleAsync(string roleName)
        {
            var role = await _roleManager.FindByNameAsync(roleName);
            if (role == null)
                return IdentityResult.Failed();

            return await _roleManager.DeleteAsync(role);
        }
    }
}
