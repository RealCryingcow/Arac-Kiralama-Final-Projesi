using System.ComponentModel.DataAnnotations;

namespace AracKiralamaAPI.DTOs
{
    public class CategoryDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adı zorunludur."), StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Description { get; set; }

        [StringLength(50)]
        public string? Icon { get; set; }

        public int CarCount { get; set; }
        public decimal? MinPrice { get; set; }
    }
}
