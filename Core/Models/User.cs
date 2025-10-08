using System.ComponentModel.DataAnnotations;

namespace Core.Models
{
    public class User : BaseEntity<int>
    {
        [Required]
        public string Username { get; set; } = string.Empty;

        public string Firstname { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;
    }
}
