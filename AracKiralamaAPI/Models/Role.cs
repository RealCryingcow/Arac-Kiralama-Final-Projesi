using Microsoft.AspNetCore.Identity;

namespace AracKiralamaAPI.Models
{
    public class Role : IdentityRole
    {
        public Role() { }

        public Role(string name) : base(name) { }

        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
