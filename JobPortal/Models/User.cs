using System.ComponentModel.DataAnnotations;

namespace JobPortal.Models
{
    public static class Roles
    {
        public const string Employer = "Employer";
        public const string Candidate = "Candidate";
    }

    public class User
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string Role { get; set; } = Roles.Candidate;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<Job> Jobs { get; set; } = new List<Job>();
        public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
    }
}
