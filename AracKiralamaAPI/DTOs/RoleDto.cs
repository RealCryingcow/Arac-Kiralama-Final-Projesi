using System.ComponentModel.DataAnnotations;

namespace AracKiralamaAPI.DTOs
{
    public class RoleDto
    {
        public string? Id { get; set; }

        [Required(ErrorMessage = "Rol adı zorunludur."), StringLength(50, MinimumLength = 2)]
        [RegularExpression(@"^[A-Za-zÇĞİÖŞÜçğıöşü0-9_]+$", ErrorMessage = "Rol adı boşluk ve özel karakter içeremez.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Description { get; set; }

        public int UserCount { get; set; }
        public bool IsSystem { get; set; }
    }
}
