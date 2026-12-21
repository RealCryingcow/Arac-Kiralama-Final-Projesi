using System.ComponentModel.DataAnnotations;

namespace AracKiralamaAPI.DTOs
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "Ad soyad zorunludur."), StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta zorunludur."), EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon zorunludur."), StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
        public DateTime? BirthDate { get; set; }

        [Required(ErrorMessage = "Ehliyet alış tarihi zorunludur.")]
        public DateTime? LicenseDate { get; set; }

        [StringLength(30)]
        public string? DriverLicenseNo { get; set; }

        [Required(ErrorMessage = "Şifre zorunludur."), StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
        public string Password { get; set; } = string.Empty;
    }
}
