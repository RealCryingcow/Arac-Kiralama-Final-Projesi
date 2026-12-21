using System.ComponentModel.DataAnnotations;
using AracKiralamaAPI.Models;

namespace AracKiralamaAPI.DTOs
{
    public class CarSaveDto
    {
        [Required(ErrorMessage = "Marka zorunludur."), StringLength(50)]
        public string Brand { get; set; } = string.Empty;

        [Required(ErrorMessage = "Model zorunludur."), StringLength(50)]
        public string Model { get; set; } = string.Empty;

        [Range(1990, 2100, ErrorMessage = "Geçerli bir model yılı girin.")]
        public int Year { get; set; }

        [Required(ErrorMessage = "Plaka zorunludur."), StringLength(15)]
        public string Plate { get; set; } = string.Empty;

        [StringLength(30)]
        public string? Color { get; set; }

        public FuelType FuelType { get; set; }
        public TransmissionType Transmission { get; set; }

        [Range(1, 20)]
        public int Seats { get; set; } = 5;

        [Range(2, 6)]
        public int Doors { get; set; } = 4;

        [Range(0, 10)]
        public int LuggageCount { get; set; } = 2;

        [Range(0, 1000000)]
        public int Mileage { get; set; }

        [Range(18, 30)]
        public int MinDriverAge { get; set; } = 21;

        [Range(0, 10)]
        public int MinLicenseYears { get; set; } = 2;

        [Range(1, 1000000, ErrorMessage = "Günlük fiyat 0'dan büyük olmalıdır.")]
        public decimal DailyPrice { get; set; }

        [Range(0, 1000000)]
        public decimal Deposit { get; set; }

        [StringLength(2000)]
        public string? Description { get; set; }

        public bool HasAirConditioning { get; set; } = true;
        public bool IsActive { get; set; } = true;
        public bool IsFeatured { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Kategori seçin.")]
        public int CategoryId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Şube seçin.")]
        public int LocationId { get; set; }

        public IFormFile? Image { get; set; }
    }
}
