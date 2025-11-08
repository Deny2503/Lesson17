using System.ComponentModel.DataAnnotations;

namespace Lesson17.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Username { get; set; } = "";

        [Required, EmailAddress]
        public string Email { get; set; } = "";

        public string? PasswordHash { get; set; }
        public string Role { get; set; } = "User";
    }
}
