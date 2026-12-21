using System.ComponentModel.DataAnnotations;

namespace AracKiralamaAPI.DTOs
{
    public class LocationDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Şube adı zorunludur."), StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şehir zorunludur."), StringLength(50)]
        public string City { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Address { get; set; }

        [StringLength(20)]
        public string? Phone { get; set; }

        public bool IsActive { get; set; } = true;
        public int CarCount { get; set; }
    }
}
