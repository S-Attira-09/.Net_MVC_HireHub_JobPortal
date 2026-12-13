namespace LibraryManagementSystem.Services
{
    /// <summary>Storage abstraction so the data source can be swapped (file, database...).</summary>
    public interface IStorage
    {
        LibraryData Load();
        void Save(LibraryData data);
    }

    /// <summary>Everything the library keeps.</summary>
    public class LibraryData
    {
        public List<Models.Book> Books { get; set; } = new();
        public List<Models.Member> Members { get; set; } = new();
        public List<Models.Loan> Loans { get; set; } = new();
    }
}
