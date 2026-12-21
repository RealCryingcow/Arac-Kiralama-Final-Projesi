using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AracKiralamaAPI.Models
{
    public class Car : BaseEntity
    {
        [Required, StringLength(50)]
        public string Brand { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string Model { get; set; } = string.Empty;

        public int Year { get; set; }

        [Required, StringLength(15)]
        public string Plate { get; set; } = string.Empty;

        [StringLength(30)]
        public string? Color { get; set; }

        public FuelType FuelType { get; set; }
        public TransmissionType Transmission { get; set; }
        public int Seats { get; set; } = 5;
        public int Doors { get; set; } = 4;
        public int LuggageCount { get; set; } = 2;
        public int Mileage { get; set; }
        public int MinDriverAge { get; set; } = 21;
        public int MinLicenseYears { get; set; } = 2;

        [Column(TypeName = "decimal(18,2)")]
        public decimal DailyPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Deposit { get; set; }

        [StringLength(300)]
        public string? ImageUrl { get; set; }

        [StringLength(2000)]
        public string? Description { get; set; }

        public bool HasAirConditioning { get; set; } = true;
        public bool IsActive { get; set; } = true;
        public bool IsFeatured { get; set; }

        public int CategoryId { get; set; }
        public int LocationId { get; set; }

        public virtual Category? Category { get; set; }
        public virtual Location? Location { get; set; }
        public virtual ICollection<Reservation>? Reservations { get; set; }
        public virtual ICollection<Review>? Reviews { get; set; }
    }
}
