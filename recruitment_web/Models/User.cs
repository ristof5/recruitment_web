using System.ComponentModel.DataAnnotations;

namespace recruitment_web.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Username { get; set; }

        [Required]
        [StringLength(255)]
        public string PasswordHash { get; set; }

        [StringLength(20)]
        public string Role { get; set; } = "Admin";

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
