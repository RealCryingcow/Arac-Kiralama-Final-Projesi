using System.ComponentModel.DataAnnotations;

namespace AracKiralamaAPI.DTOs
{
    public class ProfileDto
    {
        [Required(ErrorMessage = "Ad soyad zorunludur."), StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        public string? Email { get; set; }

        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        public DateTime? BirthDate { get; set; }
        public DateTime? LicenseDate { get; set; }

        [StringLength(30)]
        public string? DriverLicenseNo { get; set; }

        [StringLength(250)]
        public string? Address { get; set; }

        public DateTime CreatedAt { get; set; }
        public List<string> Roles { get; set; } = new();
    }
}
