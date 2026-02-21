using System.ComponentModel.DataAnnotations;

namespace recruitment_web.Models
{
    public class Application
    {
        public int Id { get; set; }

        public int JobId { get; set; }

        [Required(ErrorMessage = "Nama wajib di isi")]
        [StringLength(100)]
        public string ApplicantName { get; set; }

        [Required(ErrorMessage = "Email wajib di isi")]
        [EmailAddress(ErrorMessage = "Format email tidak valid")]
        [StringLength(100)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Nomor whatsapp wajib di isi")]
        [Phone(ErrorMessage = "format nomor tidak valid")]
        [StringLength(20)]
        public string WhatsAppNumber { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, Contacted, Interview, Accepted, Rejected
        
        public DateTime AppliedDate { get; set; } = DateTime.Now;

        [StringLength(500)]
        public string? Notes { get; set; }

        public Job? Job { get; set; }
    }
}
