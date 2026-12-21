using AracKiralamaAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AracKiralamaAPI.Repositories
{
    public class LocationRepository : GenericRepository<Location>
    {
        public LocationRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<List<Location>> GetWithCarsAsync(bool onlyActive)
        {
            var query = _dbSet.Include(l => l.Cars).AsQueryable();
            if (onlyActive)
                query = query.Where(l => l.IsActive);
            return await query.OrderBy(l => l.City).ThenBy(l => l.Name).ToListAsync();
        }

        public async Task<bool> IsUsedAsync(int id)
        {
            return await _context.Cars.AnyAsync(c => c.LocationId == id)
                || await _context.Reservations.AnyAsync(r => r.PickupLocationId == id || r.ReturnLocationId == id);
        }
    }
}
