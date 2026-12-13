using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace JobPortal.Models.ViewModels
{
    public class HomeViewModel
    {
        public List<Job> LatestJobs { get; set; } = new();
        public Dictionary<string, int> CategoryCounts { get; set; } = new();
        public int TotalJobs { get; set; }
        public int TotalCompanies { get; set; }
        public int TotalCandidates { get; set; }
    }

    public class JobSearchViewModel
    {
        public string? Keyword { get; set; }
        public string? Location { get; set; }
        public string? Category { get; set; }
        public string? JobType { get; set; }
        public string? Experience { get; set; }
        public List<Job> Jobs { get; set; } = new();
        public int Page { get; set; } = 1;
        public int TotalPages { get; set; }
        public int TotalResults { get; set; }
    }

    public class ApplyViewModel
    {
        public int JobId { get; set; }
        public string? JobTitle { get; set; }
        public string? Company { get; set; }

        [Required, Phone, StringLength(15)]
        [Display(Name = "Phone Number")]
        public string Phone { get; set; } = string.Empty;

        [StringLength(2000)]
        [Display(Name = "Cover Letter (optional)")]
        public string? CoverLetter { get; set; }

        [Required(ErrorMessage = "Please upload your resume.")]
        [Display(Name = "Resume (PDF, max 2 MB)")]
        public IFormFile? Resume { get; set; }
    }

    public class EmployerDashboardViewModel
    {
        public List<Job> Jobs { get; set; } = new();
        public int TotalApplications { get; set; }
        public int Shortlisted { get; set; }
        public int ActiveJobs { get; set; }
    }
}
