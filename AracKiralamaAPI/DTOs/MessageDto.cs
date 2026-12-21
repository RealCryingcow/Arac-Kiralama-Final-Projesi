using System.ComponentModel.DataAnnotations;

namespace AracKiralamaAPI.DTOs
{
    public class MessageDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad soyad zorunludur."), StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta zorunludur."), EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Konu zorunludur."), StringLength(150)]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mesaj zorunludur."), StringLength(2000, MinimumLength = 10, ErrorMessage = "Mesaj en az 10 karakter olmalıdır.")]
        public string Message { get; set; } = string.Empty;

        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
