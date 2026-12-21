using System.ComponentModel.DataAnnotations;

namespace AracKiralamaAPI.Models
{
    public class Review : BaseEntity
    {
        public int CarId { get; set; }
        public string UserId { get; set; } = string.Empty;

        [Range(1, 5)]
        public int Rating { get; set; }

        [Required, StringLength(1000)]
        public string Comment { get; set; } = string.Empty;

        public bool IsApproved { get; set; }

        public virtual Car? Car { get; set; }
        public virtual AppUser? User { get; set; }
    }
}
