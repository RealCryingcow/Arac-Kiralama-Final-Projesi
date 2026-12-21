using System.Globalization;
using AracKiralamaAPI.DTOs;
using AracKiralamaAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AracKiralamaAPI.Repositories
{
    public class ReservationRepository : GenericRepository<Reservation>
    {
        private static readonly ReservationStatus[] RevenueStatuses = { ReservationStatus.Onaylandi, ReservationStatus.Kirada, ReservationStatus.Tamamlandi };
        private readonly CarRepository _carRepository;

        public ReservationRepository(ApplicationDbContext context, CarRepository carRepository) : base(context)
        {
            _carRepository = carRepository;
        }

        private IQueryable<Reservation> WithDetails()
        {
            return _dbSet
                .Include(r => r.Car).ThenInclude(c => c!.Category)
                .Include(r => r.User)
                .Include(r => r.PickupLocation)
                .Include(r => r.ReturnLocation);
        }

        public override async Task<Reservation?> GetByIdAsync(int id)
        {
            return await WithDetails().FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<List<Reservation>> GetByUserAsync(string userId)
        {
            return await WithDetails().Where(r => r.UserId == userId).OrderByDescending(r => r.CreatedAt).ToListAsync();
        }

        public async Task<List<Reservation>> GetFilteredAsync(ReservationStatus? status, string? search, int take = 500)
        {
            var query = WithDetails();
            if (status.HasValue)
                query = query.Where(r => r.Status == status);
            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                query = query.Where(r => r.ReservationNo.Contains(s) || r.User!.FullName.Contains(s) || r.User.Email!.Contains(s) || r.Car!.Plate.Contains(s));
            }
            return await query.OrderByDescending(r => r.CreatedAt).Take(take).ToListAsync();
        }

        public async Task<List<Reservation>> GetTodayAsync(bool pickups)
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);
            return pickups
                ? await WithDetails().Where(r => r.PickupDate >= today && r.PickupDate < tomorrow && r.Status == ReservationStatus.Onaylandi).OrderBy(r => r.PickupDate).ToListAsync()
                : await WithDetails().Where(r => r.ReturnDate >= today && r.ReturnDate < tomorrow && r.Status == ReservationStatus.Kirada).OrderBy(r => r.ReturnDate).ToListAsync();
        }

        public async Task<decimal> GetRevenueAsync(DateTime? from = null)
        {
            var query = _dbSet.Where(r => RevenueStatuses.Contains(r.Status));
            if (from.HasValue)
                query = query.Where(r => r.CreatedAt >= from);
            return await query.SumAsync(r => (decimal?)r.TotalPrice) ?? 0;
        }

        public async Task<ChartDto> GetChartAsync(int months)
        {
            var tr = new CultureInfo("tr-TR");
            var first = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-(months - 1));

            var monthly = await _dbSet
                .Where(r => RevenueStatuses.Contains(r.Status) && r.CreatedAt >= first)
                .GroupBy(r => new { r.CreatedAt.Year, r.CreatedAt.Month })
                .Select(g => new { g.Key.Year, g.Key.Month, Total = g.Sum(x => x.TotalPrice), Count = g.Count() })
                .ToListAsync();

            var byCategory = await _dbSet
                .Where(r => r.Status != ReservationStatus.IptalEdildi && r.Status != ReservationStatus.Reddedildi)
                .GroupBy(r => r.Car!.Category!.Name)
                .Select(g => new { Name = g.Key, Count = g.Count() })
                .ToListAsync();

            var chart = new ChartDto();
            for (int i = 0; i < months; i++)
            {
                var m = first.AddMonths(i);
                var item = monthly.FirstOrDefault(x => x.Year == m.Year && x.Month == m.Month);
                chart.Labels.Add(m.ToString("MMM yyyy", tr));
                chart.Revenue.Add(item?.Total ?? 0);
                chart.Counts.Add(item?.Count ?? 0);
            }
            chart.Categories = byCategory.Select(x => x.Name).ToList();
            chart.CategoryCounts = byCategory.Select(x => x.Count).ToList();
            return chart;
        }

        public async Task<bool> HasCompletedRentalAsync(string userId, int carId)
        {
            return await _dbSet.AnyAsync(r => r.UserId == userId && r.CarId == carId && r.Status == ReservationStatus.Tamamlandi);
        }

        public async Task<string> GenerateNoAsync()
        {
            string no;
            do
            {
                no = "AK" + DateTime.Now.ToString("yyMMdd") + Random.Shared.Next(1000, 9999);
            }
            while (await _dbSet.AnyAsync(r => r.ReservationNo == no));
            return no;
        }

        public async Task<QuoteDto> QuoteAsync(Car car, ReservationCreateDto d, AppUser? user)
        {
            var q = new QuoteDto { DailyPrice = car.DailyPrice, Deposit = car.Deposit };

            if (!car.IsActive)
                return Fail(q, "Bu araç şu anda kiralamaya kapalı.");
            if (d.PickupDate < DateTime.Now.AddHours(1))
                return Fail(q, "Alış zamanı en az 1 saat sonrası olmalıdır.");
            if (d.ReturnDate <= d.PickupDate)
                return Fail(q, "İade tarihi alış tarihinden sonra olmalıdır.");
            if ((d.ReturnDate - d.PickupDate).TotalDays > 90)
                return Fail(q, "Tek seferde en fazla 90 günlük kiralama yapılabilir.");

            if (user != null)
            {
                if (user.BirthDate.HasValue && YearsBetween(user.BirthDate.Value, d.PickupDate) < car.MinDriverAge)
                    return Fail(q, $"Bu araç için minimum sürücü yaşı {car.MinDriverAge}.");
                if (user.LicenseDate.HasValue && YearsBetween(user.LicenseDate.Value, d.PickupDate) < car.MinLicenseYears)
                    return Fail(q, $"Bu araç için en az {car.MinLicenseYears} yıllık ehliyet gerekir.");
            }

            if (!await _carRepository.IsAvailableAsync(car.Id, d.PickupDate, d.ReturnDate))
                return Fail(q, "Seçtiğiniz tarihlerde bu araç dolu. Lütfen farklı tarih veya araç seçin.");

            var days = Pricing.Days(d.PickupDate, d.ReturnDate);
            var baseTotal = car.DailyPrice * days;
            var rate = Pricing.DiscountRate(days);
            var extras = ((d.ChildSeat ? Pricing.ChildSeatPerDay : 0) + (d.ExtraDriver ? Pricing.ExtraDriverPerDay : 0) + (d.FullInsurance ? Pricing.FullInsurancePerDay : 0)) * days;

            q.Available = true;
            q.Message = "Araç seçtiğiniz tarihlerde müsait.";
            q.Days = days;
            q.BaseTotal = baseTotal;
            q.DiscountRate = rate;
            q.Discount = Math.Round(baseTotal * rate, 2);
            q.Extras = extras;
            q.DropOffFee = d.PickupLocationId != d.ReturnLocationId ? Pricing.DropOffFee : 0;
            q.Total = baseTotal - q.Discount + extras + q.DropOffFee;
            return q;
        }

        private static QuoteDto Fail(QuoteDto q, string message)
        {
            q.Available = false;
            q.Message = message;
            return q;
        }

        private static int YearsBetween(DateTime from, DateTime at)
        {
            var years = at.Year - from.Year;
            if (from.Date > at.AddYears(-years).Date)
                years--;
            return years;
        }
    }
}
