using AracKiralamaAPI.DTOs;
using AracKiralamaAPI.Models;
using AracKiralamaAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AracKiralamaAPI.Controllers
{
    [Authorize(Roles = RoleNames.Admin)]
    public class UsersController : BaseController
    {
        private readonly UserRepository _userRepository;

        public UsersController(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers([FromQuery] string? search, [FromQuery] string? role)
        {
            IEnumerable<AppUser> users = string.IsNullOrEmpty(role)
                ? await _userRepository.GetAllAsync()
                : await _userRepository.GetUsersInRoleAsync(role);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLowerInvariant();
                users = users.Where(u => u.FullName.ToLowerInvariant().Contains(s) || (u.Email ?? string.Empty).ToLowerInvariant().Contains(s));
            }

            var counts = await _userRepository.GetReservationCountsAsync();
            var list = new List<UserDto>();
            foreach (var u in users.OrderByDescending(u => u.CreatedAt))
            {
                list.Add(new UserDto
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    PhoneNumber = u.PhoneNumber,
                    CreatedAt = u.CreatedAt,
                    IsLocked = u.LockoutEnd.HasValue && u.LockoutEnd > DateTimeOffset.Now,
                    ReservationCount = counts.TryGetValue(u.Id, out var c) ? c : 0,
                    Roles = (await _userRepository.GetRolesAsync(u)).ToList()
                });
            }
            return Ok(list);
        }

        [HttpPut("{id}/roles")]
        public async Task<IActionResult> UpdateRoles(string id, [FromBody] UserRolesDto dto)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return NotFound(new { message = "Kullanıcı bulunamadı." });

            foreach (var role in dto.Roles)
            {
                if (!await _userRepository.RoleExistsAsync(role))
                    return Fail($"'{role}' adında bir rol yok.");
            }

            var current = await _userRepository.GetRolesAsync(user);
            if (user.Id == UserId && current.Contains(RoleNames.Admin) && !dto.Roles.Contains(RoleNames.Admin))
                return Fail("Kendi Admin yetkinizi kaldıramazsınız.");

            var removed = await _userRepository.RemoveFromRolesAsync(user, current.Except(dto.Roles));
            if (!removed.Succeeded)
                return Fail(removed);
            var added = await _userRepository.AddToRolesAsync(user, dto.Roles.Except(current));
            if (!added.Succeeded)
                return Fail(added);

            return Done($"{user.FullName} kullanıcısının rolleri güncellendi.");
        }

        [HttpPatch("{id}/toggle-lock")]
        public async Task<IActionResult> ToggleLock(string id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return NotFound(new { message = "Kullanıcı bulunamadı." });
            if (user.Id == UserId)
                return Fail("Kendi hesabınızı askıya alamazsınız.");

            var locked = await _userRepository.ToggleLockAsync(user);
            return Done(locked ? $"{user.FullName} hesabı askıya alındı." : $"{user.FullName} hesabı aktif edildi.", new { value = locked });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return NotFound(new { message = "Kullanıcı bulunamadı." });
            if (user.Id == UserId)
                return Fail("Kendi hesabınızı silemezsiniz.");

            var result = await _userRepository.DeleteAsync(user);
            return result.Succeeded ? Done($"{user.FullName} silindi.") : Fail(result);
        }
    }
}
