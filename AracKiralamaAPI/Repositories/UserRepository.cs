using AracKiralamaAPI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AracKiralamaAPI.Repositories
{
    public class UserRepository
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<Role> _roleManager;
        private readonly ApplicationDbContext _context;

        public UserRepository(UserManager<AppUser> userManager, RoleManager<Role> roleManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        public Task<AppUser?> GetByIdAsync(string id) => _userManager.FindByIdAsync(id);
        public Task<AppUser?> GetByEmailAsync(string email) => _userManager.FindByEmailAsync(email);
        public Task<IdentityResult> CreateAsync(AppUser user, string password) => _userManager.CreateAsync(user, password);
        public Task<IdentityResult> UpdateAsync(AppUser user) => _userManager.UpdateAsync(user);
        public Task<IdentityResult> DeleteAsync(AppUser user) => _userManager.DeleteAsync(user);
        public Task<bool> CheckPasswordAsync(AppUser user, string password) => _userManager.CheckPasswordAsync(user, password);
        public Task<IdentityResult> ChangePasswordAsync(AppUser user, string current, string newPassword) => _userManager.ChangePasswordAsync(user, current, newPassword);
        public Task<IList<string>> GetRolesAsync(AppUser user) => _userManager.GetRolesAsync(user);
        public Task<IdentityResult> AddToRoleAsync(AppUser user, string role) => _userManager.AddToRoleAsync(user, role);
        public Task<IdentityResult> AddToRolesAsync(AppUser user, IEnumerable<string> roles) => _userManager.AddToRolesAsync(user, roles);
        public Task<IdentityResult> RemoveFromRolesAsync(AppUser user, IEnumerable<string> roles) => _userManager.RemoveFromRolesAsync(user, roles);
        public Task<IList<AppUser>> GetUsersInRoleAsync(string role) => _userManager.GetUsersInRoleAsync(role);
        public Task<int> CountAsync() => _userManager.Users.CountAsync();
        public Task<List<AppUser>> GetAllAsync() => _userManager.Users.OrderByDescending(u => u.CreatedAt).ToListAsync();

        public async Task<bool> IsLockedOutAsync(AppUser user) => await _userManager.IsLockedOutAsync(user);

        public async Task<bool> ToggleLockAsync(AppUser user)
        {
            var locked = await _userManager.IsLockedOutAsync(user);
            await _userManager.SetLockoutEnabledAsync(user, true);
            await _userManager.SetLockoutEndDateAsync(user, locked ? null : DateTimeOffset.MaxValue);
            return !locked;
        }

        public async Task AccessFailedAsync(AppUser user) => await _userManager.AccessFailedAsync(user);
        public async Task ResetAccessFailedAsync(AppUser user) => await _userManager.ResetAccessFailedCountAsync(user);

        public async Task<Dictionary<string, int>> GetReservationCountsAsync()
        {
            return await _context.Reservations
                .GroupBy(r => r.UserId)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count);
        }

        public async Task<int> CountCustomersAsync()
        {
            return await _context.Reservations.Select(r => r.UserId).Distinct().CountAsync();
        }

        public Task<List<Role>> GetRolesListAsync() => _roleManager.Roles.OrderBy(r => r.Name).ToListAsync();
        public Task<Role?> GetRoleByIdAsync(string id) => _roleManager.FindByIdAsync(id);
        public Task<bool> RoleExistsAsync(string name) => _roleManager.RoleExistsAsync(name);
        public Task<IdentityResult> CreateRoleAsync(Role role) => _roleManager.CreateAsync(role);
        public Task<IdentityResult> UpdateRoleAsync(Role role) => _roleManager.UpdateAsync(role);
        public Task<IdentityResult> DeleteRoleAsync(Role role) => _roleManager.DeleteAsync(role);
    }
}
