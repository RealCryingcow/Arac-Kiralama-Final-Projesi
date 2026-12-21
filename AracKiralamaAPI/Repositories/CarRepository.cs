using AracKiralamaAPI.DTOs;
using AracKiralamaAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AracKiralamaAPI.Repositories
{
    public class CarRepository : GenericRepository<Car>
    {
        private static readonly ReservationStatus[] FreeStatuses = { ReservationStatus.IptalEdildi, ReservationStatus.Reddedildi, ReservationStatus.Tamamlandi };

        public CarRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override async Task<Car?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(c => c.Category)
                .Include(c => c.Location)
                .Include(c => c.Reviews!).ThenInclude(r => r.User)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<List<Car>> SearchAsync(CarFilterDto f, bool includeInactive = false)
        {
            var query = _dbSet
                .Include(c => c.Category)
                .Include(c => c.Location)
                .Include(c => c.Reviews)
                .AsQueryable();

            if (!includeInactive)
                query = query.Where(c => c.IsActive);

            if (!string.IsNullOrWhiteSpace(f.Search))
            {
                var s = f.Search.Trim();
                query = query.Where(c => c.Brand.Contains(s) || c.Model.Contains(s) || c.Plate.Contains(s));
            }
            if (f.CategoryId.HasValue)
                query = query.Where(c => c.CategoryId == f.CategoryId);
            if (f.LocationId.HasValue)
                query = query.Where(c => c.LocationId == f.LocationId);
            if (Enum.TryParse<FuelType>(f.FuelType, out var fuel))
                query = query.Where(c => c.FuelType == fuel);
            if (Enum.TryParse<TransmissionType>(f.Transmission, out var gear))
                query = query.Where(c => c.Transmission == gear);
            if (f.MinSeats.HasValue)
                query = query.Where(c => c.Seats >= f.MinSeats);
            if (f.MaxPrice.HasValue)
                query = query.Where(c => c.DailyPrice <= f.MaxPrice);

            if (f.PickupDate.HasValue && f.ReturnDate.HasValue && f.ReturnDate > f.PickupDate)
            {
                var start = f.PickupDate.Value;
                var end = f.ReturnDate.Value;
                query = query.Where(c => !c.Reservations!.Any(r => !FreeStatuses.Contains(r.Status) && r.PickupDate < end && r.ReturnDate > start));
            }

            query = f.Sort switch
            {
                "price_asc" => query.OrderBy(c => c.DailyPrice),
                "price_desc" => query.OrderByDescending(c => c.DailyPrice),
                "year_desc" => query.OrderByDescending(c => c.Year),
                _ => query.OrderByDescending(c => c.IsFeatured).ThenBy(c => c.DailyPrice)
            };

            return await query.AsNoTracking().ToListAsync();
        }

        public async Task<List<Car>> GetFeaturedAsync(int count)
        {
            return await _dbSet
                .Include(c => c.Category)
                .Include(c => c.Location)
                .Include(c => c.Reviews)
                .Where(c => c.IsActive && c.IsFeatured)
                .OrderBy(c => c.DailyPrice)
                .Take(count)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<bool> IsAvailableAsync(int carId, DateTime pickup, DateTime ret, int? excludeReservationId = null)
        {
            return !await _context.Reservations.AnyAsync(r =>
                r.CarId == carId &&
                (excludeReservationId == null || r.Id != excludeReservationId) &&
                !FreeStatuses.Contains(r.Status) &&
                r.PickupDate < ret && r.ReturnDate > pickup);
        }

        public async Task<bool> PlateExistsAsync(string plate, int? excludeId = null)
        {
            var normalized = string.Join(' ', plate.ToUpperInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));
            return await _dbSet.AnyAsync(c => c.Plate == normalized && (excludeId == null || c.Id != excludeId));
        }

        public async Task<bool> HasReservationsAsync(int id)
        {
            return await _context.Reservations.AnyAsync(r => r.CarId == id);
        }
    }
}
