using System.ComponentModel.DataAnnotations;

namespace Library_Management_System.DTO.Auth
{
    public class Login
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
