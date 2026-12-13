namespace LibraryManagementSystem.Exceptions
{
    /// <summary>Thrown when a library rule is broken (e.g. book not available).</summary>
    public class LibraryException : Exception
    {
        public LibraryException(string message) : base(message) { }
    }
}
