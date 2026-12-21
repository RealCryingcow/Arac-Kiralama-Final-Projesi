using System.ComponentModel.DataAnnotations;

namespace AracKiralamaAPI.Models
{
    public class Location : BaseEntity
    {
        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string City { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Address { get; set; }

        [StringLength(20)]
        public string? Phone { get; set; }

        public bool IsActive { get; set; } = true;

        public virtual ICollection<Car>? Cars { get; set; }
    }
}
