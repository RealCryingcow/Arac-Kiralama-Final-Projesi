using AracKiralamaAPI.DTOs;
using AracKiralamaAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AracKiralamaAPI.Repositories
{
    public class CategoryRepository : GenericRepository<Category>
    {
        public CategoryRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<List<CategoryDto>> GetWithCountsAsync()
        {
            return await _dbSet
                .OrderBy(c => c.Name)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    Icon = c.Icon,
                    CarCount = c.Cars!.Count(x => x.IsActive),
                    MinPrice = c.Cars!.Where(x => x.IsActive).Min(x => (decimal?)x.DailyPrice)
                })
                .ToListAsync();
        }

        public async Task<bool> HasCarsAsync(int id)
        {
            return await _context.Cars.AnyAsync(c => c.CategoryId == id);
        }
    }
}
