using System.ComponentModel.DataAnnotations;

namespace Lesson17.DTOs
{
    public class RegisterDto
    {
        [Required]
        public string Username { get; set; } = "";

        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required, MinLength(4)]
        public string Password { get; set; } = "";

        public string Role { get; set; } = "User";
    }
}
