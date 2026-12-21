using AracKiralamaAPI.DTOs;
using AracKiralamaAPI.Mapping;
using AracKiralamaAPI.Models;
using AracKiralamaAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AracKiralamaAPI.Controllers
{
    public class LocationsController : BaseController
    {
        private readonly LocationRepository _locationRepository;

        public LocationsController(LocationRepository locationRepository)
        {
            _locationRepository = locationRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetLocations([FromQuery] bool all = false)
        {
            var onlyActive = !(all && User.IsInRole(RoleNames.Admin));
            var locations = await _locationRepository.GetWithCarsAsync(onlyActive);
            return Ok(locations.Select(l => l.ToDto()));
        }

        [Authorize(Roles = RoleNames.Admin)]
        [HttpPost]
        public async Task<IActionResult> CreateLocation([FromBody] LocationDto dto)
        {
            var location = new Location { Name = dto.Name.Trim(), City = dto.City.Trim(), Address = dto.Address, Phone = dto.Phone, IsActive = dto.IsActive };
            await _locationRepository.AddAsync(location);
            await _locationRepository.SaveChangesAsync();
            return Done($"'{location.Name}' şubesi eklendi.");
        }

        [Authorize(Roles = RoleNames.Admin)]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateLocation(int id, [FromBody] LocationDto dto)
        {
            var location = await _locationRepository.GetByIdAsync(id);
            if (location == null)
                return NotFound(new { message = "Şube bulunamadı." });

            location.Name = dto.Name.Trim();
            location.City = dto.City.Trim();
            location.Address = dto.Address;
            location.Phone = dto.Phone;
            location.IsActive = dto.IsActive;
            _locationRepository.Update(location);
            await _locationRepository.SaveChangesAsync();
            return Done("Şube güncellendi.");
        }

        [Authorize(Roles = RoleNames.Admin)]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteLocation(int id)
        {
            var location = await _locationRepository.GetByIdAsync(id);
            if (location == null)
                return NotFound(new { message = "Şube bulunamadı." });

            if (await _locationRepository.IsUsedAsync(id))
            {
                location.IsActive = false;
                _locationRepository.Update(location);
                await _locationRepository.SaveChangesAsync();
                return Done("Şubeye bağlı araç veya rezervasyon olduğu için silinmedi, pasife alındı.");
            }

            _locationRepository.Remove(location);
            await _locationRepository.SaveChangesAsync();
            return Done("Şube silindi.");
        }
    }
}
