namespace LibraryManagementSystem.Models
{
    /// <summary>A record of one book issued to one member.</summary>
    public class Loan
    {
        public const int LoanDays = 14;
        public const decimal FinePerDay = 20m; // Rs. 20 per late day

        public int Id { get; set; }
        public int BookId { get; set; }
        public int MemberId { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal Fine { get; set; }

        public bool IsReturned => ReturnDate.HasValue;
        public bool IsOverdue => !IsReturned && DateTime.Today > DueDate;

        /// <summary>Fine for returning on the given date (0 if on time).</summary>
        public decimal CalculateFine(DateTime returnDate)
        {
            int lateDays = (returnDate.Date - DueDate.Date).Days;
            return lateDays > 0 ? lateDays * FinePerDay : 0;
        }
    }
}
