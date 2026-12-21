using System.ComponentModel.DataAnnotations;

namespace AracKiralamaAPI.DTOs
{
    public class ReviewDto
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue)]
        public int CarId { get; set; }

        public string? CarName { get; set; }
        public string? UserName { get; set; }

        [Range(1, 5, ErrorMessage = "1-5 arası puan verin.")]
        public int Rating { get; set; }

        [Required(ErrorMessage = "Yorum zorunludur."), StringLength(1000, MinimumLength = 10, ErrorMessage = "Yorum 10-1000 karakter olmalıdır.")]
        public string Comment { get; set; } = string.Empty;

        public bool IsApproved { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
