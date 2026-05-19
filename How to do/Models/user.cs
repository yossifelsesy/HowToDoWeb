using System.ComponentModel.DataAnnotations;

namespace HowToDoWeb.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Username { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        // --- NEW FIELDS FOR EMAIL VERIFICATION ---
        [Required]
        public string Email { get; set; }

        public bool IsEmailConfirmed { get; set; } = false;

        public string? VerificationCode { get; set; }
    }
}