using System.ComponentModel.DataAnnotations;

namespace JobPortal.Models
{
    public class Job
    {
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(100)]
        [Display(Name = "Company Name")]
        public string Company { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Location { get; set; } = string.Empty;

        [Required, StringLength(30)]
        [Display(Name = "Job Type")]
        public string JobType { get; set; } = "Full Time";

        [Required, StringLength(50)]
        public string Category { get; set; } = "IT & Software";

        [StringLength(50)]
        [Display(Name = "Salary (per annum)")]
        public string? Salary { get; set; }

        [Required, StringLength(50)]
        public string Experience { get; set; } = "Fresher";

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Requirements (one per line)")]
        public string Requirements { get; set; } = string.Empty;

        [Display(Name = "Posted On")]
        public DateTime PostedOn { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        public int EmployerId { get; set; }
        public User? Employer { get; set; }

        public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();

        // Dropdown options used across the app
        public static readonly string[] JobTypes = { "Full Time", "Part Time", "Internship", "Remote", "Contract" };
        public static readonly string[] Categories = { "IT & Software", "Design", "Marketing", "Finance", "Sales", "HR", "Data Science" };
        public static readonly string[] Cities = { "Lahore", "Karachi", "Islamabad", "Rawalpindi", "Faisalabad", "Multan", "Peshawar", "Quetta", "Sialkot", "Hyderabad", "Remote" };
        public static readonly string[] ExperienceLevels = { "Fresher", "0-1 Years", "1-3 Years", "3-5 Years", "5+ Years" };
    }
}
