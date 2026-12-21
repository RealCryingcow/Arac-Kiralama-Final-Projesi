using AracKiralamaAPI.DTOs;
using AracKiralamaAPI.Models;

namespace AracKiralamaAPI.Mapping
{
    public static class MappingProfile
    {
        private static readonly ReservationStatus[] Cancellable = { ReservationStatus.Beklemede, ReservationStatus.Onaylandi };

        public static CarListDto ToListDto(this Car c)
        {
            var dto = new CarListDto();
            Fill(c, dto);
            return dto;
        }

        public static CarDetailsDto ToDetailsDto(this Car c)
        {
            var dto = new CarDetailsDto
            {
                Color = c.Color,
                Doors = c.Doors,
                Mileage = c.Mileage,
                MinDriverAge = c.MinDriverAge,
                MinLicenseYears = c.MinLicenseYears,
                Deposit = c.Deposit,
                Description = c.Description,
                HasAirConditioning = c.HasAirConditioning,
                Reviews = (c.Reviews ?? new List<Review>()).Where(r => r.IsApproved).OrderByDescending(r => r.CreatedAt).Select(r => r.ToDto()).ToList()
            };
            Fill(c, dto);
            return dto;
        }

        private static void Fill(Car c, CarListDto dto)
        {
            var approved = (c.Reviews ?? new List<Review>()).Where(r => r.IsApproved).ToList();
            dto.Id = c.Id;
            dto.Brand = c.Brand;
            dto.Model = c.Model;
            dto.FullName = $"{c.Brand} {c.Model}";
            dto.Year = c.Year;
            dto.Plate = c.Plate;
            dto.FuelType = c.FuelType.ToString();
            dto.Transmission = c.Transmission.ToString();
            dto.Seats = c.Seats;
            dto.LuggageCount = c.LuggageCount;
            dto.DailyPrice = c.DailyPrice;
            dto.ImageUrl = c.ImageUrl;
            dto.IsActive = c.IsActive;
            dto.IsFeatured = c.IsFeatured;
            dto.CategoryId = c.CategoryId;
            dto.CategoryName = c.Category?.Name;
            dto.LocationId = c.LocationId;
            dto.LocationName = c.Location?.Name;
            dto.ReviewCount = approved.Count;
            dto.Rating = approved.Count > 0 ? Math.Round(approved.Average(r => r.Rating), 1) : 0;
        }

        public static void Apply(this CarSaveDto d, Car c)
        {
            c.Brand = d.Brand.Trim();
            c.Model = d.Model.Trim();
            c.Year = d.Year;
            c.Plate = string.Join(' ', d.Plate.ToUpperInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));
            c.Color = d.Color;
            c.FuelType = d.FuelType;
            c.Transmission = d.Transmission;
            c.Seats = d.Seats;
            c.Doors = d.Doors;
            c.LuggageCount = d.LuggageCount;
            c.Mileage = d.Mileage;
            c.MinDriverAge = d.MinDriverAge;
            c.MinLicenseYears = d.MinLicenseYears;
            c.DailyPrice = d.DailyPrice;
            c.Deposit = d.Deposit;
            c.Description = d.Description;
            c.HasAirConditioning = d.HasAirConditioning;
            c.IsActive = d.IsActive;
            c.IsFeatured = d.IsFeatured;
            c.CategoryId = d.CategoryId;
            c.LocationId = d.LocationId;
        }

        public static ReviewDto ToDto(this Review r) => new()
        {
            Id = r.Id,
            CarId = r.CarId,
            CarName = r.Car == null ? null : $"{r.Car.Brand} {r.Car.Model}",
            UserName = r.User?.FullName,
            Rating = r.Rating,
            Comment = r.Comment,
            IsApproved = r.IsApproved,
            CreatedAt = r.CreatedAt
        };

        public static LocationDto ToDto(this Location l) => new()
        {
            Id = l.Id,
            Name = l.Name,
            City = l.City,
            Address = l.Address,
            Phone = l.Phone,
            IsActive = l.IsActive,
            CarCount = l.Cars?.Count ?? 0
        };

        public static MessageDto ToDto(this ContactMessage m) => new()
        {
            Id = m.Id,
            Name = m.Name,
            Email = m.Email,
            Subject = m.Subject,
            Message = m.Message,
            IsRead = m.IsRead,
            CreatedAt = m.CreatedAt
        };

        public static ReservationDto ToDto(this Reservation r) => new()
        {
            Id = r.Id,
            ReservationNo = r.ReservationNo,
            CarId = r.CarId,
            CarName = r.Car == null ? null : $"{r.Car.Brand} {r.Car.Model}",
            CarPlate = r.Car?.Plate,
            CarImage = r.Car?.ImageUrl,
            CategoryName = r.Car?.Category?.Name,
            UserId = r.UserId,
            CustomerName = r.User?.FullName,
            CustomerEmail = r.User?.Email,
            CustomerPhone = r.User?.PhoneNumber,
            CustomerLicenseNo = r.User?.DriverLicenseNo,
            PickupLocation = r.PickupLocation?.Name,
            ReturnLocation = r.ReturnLocation?.Name,
            PickupDate = r.PickupDate,
            ReturnDate = r.ReturnDate,
            TotalDays = r.TotalDays,
            ChildSeat = r.ChildSeat,
            ExtraDriver = r.ExtraDriver,
            FullInsurance = r.FullInsurance,
            DailyPrice = r.DailyPrice,
            Discount = r.Discount,
            ExtrasPrice = r.ExtrasPrice,
            DropOffFee = r.DropOffFee,
            TotalPrice = r.TotalPrice,
            Status = r.Status.ToString(),
            Note = r.Note,
            AdminNote = r.AdminNote,
            CanCancel = Cancellable.Contains(r.Status) && r.PickupDate > DateTime.Now.AddHours(24),
            CreatedAt = r.CreatedAt,
            UpdatedAt = r.UpdatedAt
        };
    }
}
