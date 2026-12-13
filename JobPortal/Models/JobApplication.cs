using System.ComponentModel.DataAnnotations;

namespace JobPortal.Models
{
    public static class ApplicationStatus
    {
        public const string Pending = "Pending";
        public const string Shortlisted = "Shortlisted";
        public const string Rejected = "Rejected";
        public static readonly string[] All = { Pending, Shortlisted, Rejected };
    }

    public class JobApplication
    {
        public int Id { get; set; }

        public int JobId { get; set; }
        public Job? Job { get; set; }

        public int CandidateId { get; set; }
        public User? Candidate { get; set; }

        [StringLength(15)]
        public string Phone { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? CoverLetter { get; set; }

        public string ResumePath { get; set; } = string.Empty;

        public DateTime AppliedOn { get; set; } = DateTime.Now;

        [StringLength(20)]
        public string Status { get; set; } = ApplicationStatus.Pending;
    }
}
