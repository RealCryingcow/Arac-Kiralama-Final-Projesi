using System.ComponentModel.DataAnnotations;

namespace AracKiralamaAPI.Models
{
    public class ContactMessage : BaseEntity
    {
        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(150)]
        public string Subject { get; set; } = string.Empty;

        [Required, StringLength(2000)]
        public string Message { get; set; } = string.Empty;

        public bool IsRead { get; set; }
    }
}
