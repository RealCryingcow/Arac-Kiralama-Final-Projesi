using AracKiralamaAPI.DTOs;
using AracKiralamaAPI.Models;
using AracKiralamaAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AracKiralamaAPI.Controllers
{
    public class CategoriesController : BaseController
    {
        private readonly CategoryRepository _categoryRepository;

        public CategoriesController(CategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            return Ok(await _categoryRepository.GetWithCountsAsync());
        }

        [Authorize(Roles = RoleNames.Admin)]
        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] CategoryDto dto)
        {
            if (await _categoryRepository.AnyAsync(c => c.Name == dto.Name.Trim()))
                return Fail("Bu isimde bir kategori zaten var.");

            var category = new Category { Name = dto.Name.Trim(), Description = dto.Description, Icon = string.IsNullOrWhiteSpace(dto.Icon) ? "fa-car" : dto.Icon.Trim() };
            await _categoryRepository.AddAsync(category);
            await _categoryRepository.SaveChangesAsync();
            return Done($"'{category.Name}' kategorisi eklendi.");
        }

        [Authorize(Roles = RoleNames.Admin)]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] CategoryDto dto)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return NotFound(new { message = "Kategori bulunamadı." });
            if (await _categoryRepository.AnyAsync(c => c.Name == dto.Name.Trim() && c.Id != id))
                return Fail("Bu isimde bir kategori zaten var.");

            category.Name = dto.Name.Trim();
            category.Description = dto.Description;
            category.Icon = string.IsNullOrWhiteSpace(dto.Icon) ? "fa-car" : dto.Icon.Trim();
            _categoryRepository.Update(category);
            await _categoryRepository.SaveChangesAsync();
            return Done("Kategori güncellendi.");
        }

        [Authorize(Roles = RoleNames.Admin)]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return NotFound(new { message = "Kategori bulunamadı." });
            if (await _categoryRepository.HasCarsAsync(id))
                return Fail("Bu kategoride araç var. Önce araçları başka kategoriye taşıyın.");

            _categoryRepository.Remove(category);
            await _categoryRepository.SaveChangesAsync();
            return Done("Kategori silindi.");
        }
    }
}
