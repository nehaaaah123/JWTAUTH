using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Api.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        // Hashed password
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
    }
}
