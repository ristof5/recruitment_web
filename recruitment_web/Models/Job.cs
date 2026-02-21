using System.ComponentModel.DataAnnotations;

namespace recruitment_web.Models
{
    public class Job
    {
        public int Id { get; set; }

        [Required (ErrorMessage = "Title Harus di isi")]
        [StringLength(200)]
        public string Title { get; set; }

        [Required (ErrorMessage = "Description Harus di isi")]
  
        public string Description { get; set; }

        [Required (ErrorMessage = "Location Harus di isi")]
        [StringLength (100)]
        public string Location { get; set; }

        [Required (ErrorMessage = "Job Type Harus di isi")]
        [StringLength (50)]
        public string JobType { get; set; } // full time, part time, 

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? ClosedDate { get; set;}

        //relasi ke applications
        public ICollection<Application>? Applications { get; set; }


    }
}
