using AracKiralamaAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AracKiralamaAPI.Repositories
{
    public class ReviewRepository : GenericRepository<Review>
    {
        public ReviewRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<List<Review>> GetListAsync(bool onlyPending)
        {
            var query = _dbSet.Include(r => r.Car).Include(r => r.User).AsQueryable();
            if (onlyPending)
                query = query.Where(r => !r.IsApproved);
            return await query.OrderBy(r => r.IsApproved).ThenByDescending(r => r.CreatedAt).ToListAsync();
        }
    }
}
