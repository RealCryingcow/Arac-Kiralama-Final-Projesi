using System.ComponentModel.DataAnnotations;

namespace AracKiralamaAPI.Models
{
    public class Category : BaseEntity
    {
        [Required, StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Description { get; set; }

        [StringLength(50)]
        public string Icon { get; set; } = "fa-car";

        public virtual ICollection<Car>? Cars { get; set; }
    }
}
