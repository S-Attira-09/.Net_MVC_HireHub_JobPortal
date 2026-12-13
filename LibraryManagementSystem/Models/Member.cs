namespace LibraryManagementSystem.Models
{
    public class Member : Person
    {
        public const int MaxBooksAllowed = 3;

        public string Email { get; set; } = string.Empty;
        public DateTime JoinedOn { get; set; } = DateTime.Today;

        public override string Role => "Member";
    }
}
