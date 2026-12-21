using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AracKiralamaAPI.Models
{
    public class ApplicationDbContext : IdentityDbContext<AppUser, Role, string>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Car> Cars { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Car>().HasIndex(c => c.Plate).IsUnique();
            builder.Entity<Car>()
                .HasOne(c => c.Category)
                .WithMany(c => c.Cars)
                .HasForeignKey(c => c.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Car>()
                .HasOne(c => c.Location)
                .WithMany(l => l.Cars)
                .HasForeignKey(c => c.LocationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Reservation>().HasIndex(r => r.ReservationNo).IsUnique();
            builder.Entity<Reservation>()
                .HasOne(r => r.Car)
                .WithMany(c => c.Reservations)
                .HasForeignKey(r => r.CarId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Reservation>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reservations)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Entity<Reservation>()
                .HasOne(r => r.PickupLocation)
                .WithMany()
                .HasForeignKey(r => r.PickupLocationId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Reservation>()
                .HasOne(r => r.ReturnLocation)
                .WithMany()
                .HasForeignKey(r => r.ReturnLocationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Review>()
                .HasOne(r => r.Car)
                .WithMany(c => c.Reviews)
                .HasForeignKey(r => r.CarId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Entity<Review>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            var seedDate = new DateTime(2026, 1, 1);

            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Ekonomik", Icon = "fa-piggy-bank", Description = "Düşük yakıt tüketimli, uygun fiyatlı şehir araçları.", CreatedAt = seedDate },
                new Category { Id = 2, Name = "Orta Sınıf", Icon = "fa-car", Description = "Uzun yol için konforlu sedan ve hatchback araçlar.", CreatedAt = seedDate },
                new Category { Id = 3, Name = "SUV", Icon = "fa-truck-monster", Description = "Geniş iç hacimli, yüksek sürüş pozisyonlu araçlar.", CreatedAt = seedDate },
                new Category { Id = 4, Name = "Lüks", Icon = "fa-gem", Description = "Premium markalar ve üst donanımlı araçlar.", CreatedAt = seedDate },
                new Category { Id = 5, Name = "Ticari / Minivan", Icon = "fa-shuttle-van", Description = "Kalabalık aileler ve yük taşıma için geniş araçlar.", CreatedAt = seedDate }
            );

            builder.Entity<Location>().HasData(
                new Location { Id = 1, Name = "İstanbul Havalimanı", City = "İstanbul", Address = "Tayakadın, Terminal Cd. No:1, Arnavutköy", Phone = "0212 000 00 01", CreatedAt = seedDate },
                new Location { Id = 2, Name = "Sabiha Gökçen Havalimanı", City = "İstanbul", Address = "Sanayi Mah. Pendik", Phone = "0216 000 00 02", CreatedAt = seedDate },
                new Location { Id = 3, Name = "Ankara Esenboğa Havalimanı", City = "Ankara", Address = "Balıkhisar, Özal Blv., Akyurt", Phone = "0312 000 00 03", CreatedAt = seedDate },
                new Location { Id = 4, Name = "İzmir Adnan Menderes Havalimanı", City = "İzmir", Address = "Dokuz Eylül, Gaziemir", Phone = "0232 000 00 04", CreatedAt = seedDate },
                new Location { Id = 5, Name = "Antalya Havalimanı", City = "Antalya", Address = "Yenigöl Mah., Muratpaşa", Phone = "0242 000 00 05", CreatedAt = seedDate }
            );

            builder.Entity<Car>().HasData(
                new Car { Id = 1, Brand = "Renault", Model = "Clio", Year = 2024, Plate = "34 AK 001", Color = "Beyaz", FuelType = FuelType.Benzin, Transmission = TransmissionType.Manuel, Seats = 5, Doors = 5, LuggageCount = 2, Mileage = 15000, DailyPrice = 1250, Deposit = 5000, MinDriverAge = 21, MinLicenseYears = 1, CategoryId = 1, LocationId = 1, IsFeatured = true, ImageUrl = "/img/car-red.svg", Description = "Şehir içi kullanım için ideal, ekonomik ve pratik hatchback.", CreatedAt = seedDate },
                new Car { Id = 2, Brand = "Fiat", Model = "Egea", Year = 2023, Plate = "34 AK 002", Color = "Gri", FuelType = FuelType.Dizel, Transmission = TransmissionType.Manuel, Seats = 5, Doors = 4, LuggageCount = 3, Mileage = 32000, DailyPrice = 1150, Deposit = 5000, MinDriverAge = 21, MinLicenseYears = 1, CategoryId = 1, LocationId = 2, ImageUrl = "/img/car-gray.svg", Description = "Geniş bagajlı, düşük yakıt tüketimli sedan.", CreatedAt = seedDate },
                new Car { Id = 3, Brand = "Toyota", Model = "Corolla Hybrid", Year = 2024, Plate = "06 AK 003", Color = "Lacivert", FuelType = FuelType.Hibrit, Transmission = TransmissionType.Otomatik, Seats = 5, Doors = 4, LuggageCount = 3, Mileage = 12000, DailyPrice = 1850, Deposit = 7500, MinDriverAge = 23, MinLicenseYears = 2, CategoryId = 2, LocationId = 3, IsFeatured = true, ImageUrl = "/img/car-blue.svg", Description = "Hibrit motoru ile hem sessiz hem çok ekonomik konforlu sedan.", CreatedAt = seedDate },
                new Car { Id = 4, Brand = "Volkswagen", Model = "Passat", Year = 2023, Plate = "35 AK 004", Color = "Siyah", FuelType = FuelType.Dizel, Transmission = TransmissionType.Otomatik, Seats = 5, Doors = 4, LuggageCount = 4, Mileage = 41000, DailyPrice = 2400, Deposit = 10000, MinDriverAge = 25, MinLicenseYears = 3, CategoryId = 2, LocationId = 4, ImageUrl = "/img/car-black.svg", Description = "Uzun yolculuklar için geniş ve konforlu iş sınıfı sedan.", CreatedAt = seedDate },
                new Car { Id = 5, Brand = "Hyundai", Model = "Tucson", Year = 2024, Plate = "07 AK 005", Color = "Beyaz", FuelType = FuelType.Benzin, Transmission = TransmissionType.Otomatik, Seats = 5, Doors = 5, LuggageCount = 4, Mileage = 9000, DailyPrice = 2750, Deposit = 10000, MinDriverAge = 25, MinLicenseYears = 3, CategoryId = 3, LocationId = 5, IsFeatured = true, ImageUrl = "/img/car-green.svg", Description = "Yüksek sürüş pozisyonu ve geniş iç hacmiyle aile dostu SUV.", CreatedAt = seedDate },
                new Car { Id = 6, Brand = "Peugeot", Model = "3008", Year = 2023, Plate = "34 AK 006", Color = "Kırmızı", FuelType = FuelType.Dizel, Transmission = TransmissionType.Otomatik, Seats = 5, Doors = 5, LuggageCount = 4, Mileage = 27000, DailyPrice = 2600, Deposit = 10000, MinDriverAge = 25, MinLicenseYears = 3, CategoryId = 3, LocationId = 1, ImageUrl = "/img/car-red.svg", Description = "Dijital kokpit ve şık tasarımıyla kompakt SUV.", CreatedAt = seedDate },
                new Car { Id = 7, Brand = "BMW", Model = "520i", Year = 2024, Plate = "34 AK 007", Color = "Siyah", FuelType = FuelType.Benzin, Transmission = TransmissionType.Otomatik, Seats = 5, Doors = 4, LuggageCount = 4, Mileage = 8000, DailyPrice = 5200, Deposit = 25000, MinDriverAge = 27, MinLicenseYears = 5, CategoryId = 4, LocationId = 1, IsFeatured = true, ImageUrl = "/img/car-black.svg", Description = "Üst segment konfor, deri döşeme ve gelişmiş sürüş destek sistemleri.", CreatedAt = seedDate },
                new Car { Id = 8, Brand = "Mercedes-Benz", Model = "Vito Tourer", Year = 2023, Plate = "07 AK 008", Color = "Gri", FuelType = FuelType.Dizel, Transmission = TransmissionType.Otomatik, Seats = 9, Doors = 4, LuggageCount = 6, Mileage = 36000, DailyPrice = 3900, Deposit = 15000, MinDriverAge = 25, MinLicenseYears = 3, CategoryId = 5, LocationId = 5, ImageUrl = "/img/car-gray.svg", Description = "9 kişilik, geniş bagajlı; kalabalık gruplar ve transfer için ideal.", CreatedAt = seedDate },
                new Car { Id = 9, Brand = "Tesla", Model = "Model Y", Year = 2025, Plate = "35 AK 009", Color = "Beyaz", FuelType = FuelType.Elektrik, Transmission = TransmissionType.Otomatik, Seats = 5, Doors = 5, LuggageCount = 4, Mileage = 5000, DailyPrice = 3600, Deposit = 15000, MinDriverAge = 25, MinLicenseYears = 3, CategoryId = 4, LocationId = 4, IsFeatured = true, ImageUrl = "/img/car-blue.svg", Description = "Tamamen elektrikli, yaklaşık 500 km menzilli premium SUV.", CreatedAt = seedDate }
            );
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries<BaseEntity>().Where(e => e.State == EntityState.Modified))
                entry.Entity.UpdatedAt = DateTime.Now;
            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
