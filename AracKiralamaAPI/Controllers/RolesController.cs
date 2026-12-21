using AracKiralamaAPI.DTOs;
using AracKiralamaAPI.Models;
using AracKiralamaAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AracKiralamaAPI.Controllers
{
    [Authorize(Roles = RoleNames.Admin)]
    public class RolesController : BaseController
    {
        private readonly UserRepository _userRepository;

        public RolesController(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetRoles()
        {
            var list = new List<RoleDto>();
            foreach (var role in await _userRepository.GetRolesListAsync())
            {
                list.Add(new RoleDto
                {
                    Id = role.Id,
                    Name = role.Name!,
                    Description = role.Description,
                    UserCount = (await _userRepository.GetUsersInRoleAsync(role.Name!)).Count,
                    IsSystem = RoleNames.System.Contains(role.Name)
                });
            }
            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRole([FromBody] RoleDto dto)
        {
            var result = await _userRepository.CreateRoleAsync(new Role(dto.Name.Trim()) { Description = dto.Description });
            return result.Succeeded ? Done($"'{dto.Name}' rolü oluşturuldu.") : Fail(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRole(string id, [FromBody] RoleDto dto)
        {
            var role = await _userRepository.GetRoleByIdAsync(id);
            if (role == null)
                return NotFound(new { message = "Rol bulunamadı." });
            if (RoleNames.System.Contains(role.Name) && dto.Name.Trim() != role.Name)
                return Fail("Sistem rollerinin adı değiştirilemez.");

            role.Name = dto.Name.Trim();
            role.Description = dto.Description;
            var result = await _userRepository.UpdateRoleAsync(role);
            return result.Succeeded ? Done("Rol güncellendi.") : Fail(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRole(string id)
        {
            var role = await _userRepository.GetRoleByIdAsync(id);
            if (role == null)
                return NotFound(new { message = "Rol bulunamadı." });
            if (RoleNames.System.Contains(role.Name))
                return Fail("Sistem rolleri (Admin, Personel, Uye) silinemez.");

            var result = await _userRepository.DeleteRoleAsync(role);
            return result.Succeeded ? Done($"'{role.Name}' rolü silindi.") : Fail(result);
        }
    }
}
