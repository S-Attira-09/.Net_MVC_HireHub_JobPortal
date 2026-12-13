using LibraryManagementSystem.Exceptions;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    /// <summary>All business rules of the library live here.</summary>
    public class LibraryService
    {
        private readonly IStorage _storage;
        private readonly LibraryData _data;

        public LibraryService(IStorage storage)
        {
            _storage = storage;
            _data = storage.Load();
        }

        public IReadOnlyList<Book> Books => _data.Books;
        public IReadOnlyList<Member> Members => _data.Members;
        public IReadOnlyList<Loan> Loans => _data.Loans;

        // ---------------- Books ----------------

        public Book AddBook(string title, string author, string category, int copies)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new LibraryException("Title is required.");
            if (string.IsNullOrWhiteSpace(author)) throw new LibraryException("Author is required.");
            if (copies < 1) throw new LibraryException("Copies must be at least 1.");

            var book = new Book
            {
                Id = NextId(_data.Books.Select(b => b.Id)),
                Title = title.Trim(),
                Author = author.Trim(),
                Category = string.IsNullOrWhiteSpace(category) ? "General" : category.Trim(),
                TotalCopies = copies,
                AvailableCopies = copies
            };
            _data.Books.Add(book);
            Save();
            return book;
        }

        /// <summary>Case-insensitive search by title, author or category.</summary>
        public List<Book> SearchBooks(string keyword) =>
            _data.Books
                .Where(b => b.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                            b.Author.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                            b.Category.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .OrderBy(b => b.Title)
                .ToList();

        public void RemoveBook(int bookId)
        {
            var book = GetBook(bookId);
            if (book.AvailableCopies < book.TotalCopies)
                throw new LibraryException("Cannot remove a book while copies are issued.");
            _data.Books.Remove(book);
            Save();
        }

        // ---------------- Members ----------------

        public Member RegisterMember(string name, string phone, string email)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new LibraryException("Name is required.");
            if (phone.Length < 10 || !phone.All(c => char.IsDigit(c) || c == '+' || c == '-'))
                throw new LibraryException("Please enter a valid phone number.");
            if (_data.Members.Any(m => m.Phone == phone))
                throw new LibraryException("A member with this phone number already exists.");

            var member = new Member
            {
                Id = NextId(_data.Members.Select(m => m.Id)),
                Name = name.Trim(),
                Phone = phone.Trim(),
                Email = email.Trim()
            };
            _data.Members.Add(member);
            Save();
            return member;
        }

        // ---------------- Issue / Return ----------------

        public Loan IssueBook(int bookId, int memberId)
        {
            var book = GetBook(bookId);
            var member = GetMember(memberId);

            if (!book.IsAvailable)
                throw new LibraryException($"'{book.Title}' has no copies available right now.");

            var activeLoans = _data.Loans.Where(l => l.MemberId == memberId && !l.IsReturned).ToList();
            if (activeLoans.Count >= Member.MaxBooksAllowed)
                throw new LibraryException($"{member.Name} already has {Member.MaxBooksAllowed} books. Return one first.");
            if (activeLoans.Any(l => l.IsOverdue))
                throw new LibraryException($"{member.Name} has an overdue book. Return it before issuing a new one.");
            if (activeLoans.Any(l => l.BookId == bookId))
                throw new LibraryException($"{member.Name} already has a copy of this book.");

            var loan = new Loan
            {
                Id = NextId(_data.Loans.Select(l => l.Id)),
                BookId = bookId,
                MemberId = memberId,
                IssueDate = DateTime.Today,
                DueDate = DateTime.Today.AddDays(Loan.LoanDays)
            };
            book.AvailableCopies--;
            _data.Loans.Add(loan);
            Save();
            return loan;
        }

        public Loan ReturnBook(int loanId)
        {
            var loan = _data.Loans.FirstOrDefault(l => l.Id == loanId)
                       ?? throw new LibraryException($"No loan found with ID {loanId}.");
            if (loan.IsReturned) throw new LibraryException("This book has already been returned.");

            loan.ReturnDate = DateTime.Today;
            loan.Fine = loan.CalculateFine(DateTime.Today);
            GetBook(loan.BookId).AvailableCopies++;
            Save();
            return loan;
        }

        // ---------------- Reports (LINQ) ----------------

        public List<Loan> ActiveLoans() =>
            _data.Loans.Where(l => !l.IsReturned).OrderBy(l => l.DueDate).ToList();

        public List<Loan> OverdueLoans() =>
            _data.Loans.Where(l => l.IsOverdue).OrderBy(l => l.DueDate).ToList();

        public decimal TotalFinesCollected() => _data.Loans.Sum(l => l.Fine);

        public List<(string Title, int TimesIssued)> MostPopularBooks(int top = 3) =>
            _data.Loans
                .GroupBy(l => l.BookId)
                .Select(g => (Title: FindBook(g.Key)?.Title ?? "(removed)", TimesIssued: g.Count()))
                .OrderByDescending(x => x.TimesIssued)
                .Take(top)
                .ToList();

        // ---------------- Helpers ----------------

        public Book GetBook(int id) =>
            FindBook(id) ?? throw new LibraryException($"No book found with ID {id}.");

        public Member GetMember(int id) =>
            _data.Members.FirstOrDefault(m => m.Id == id) ?? throw new LibraryException($"No member found with ID {id}.");

        public Book? FindBook(int id) => _data.Books.FirstOrDefault(b => b.Id == id);
        public Member? FindMember(int id) => _data.Members.FirstOrDefault(m => m.Id == id);

        private static int NextId(IEnumerable<int> ids) => ids.DefaultIfEmpty(0).Max() + 1;

        private void Save() => _storage.Save(_data);

        /// <summary>Adds sample data the first time the app runs.</summary>
        public void SeedSampleData()
        {
            if (_data.Books.Any()) return;

            AddBook("Clean Code", "Robert C. Martin", "Programming", 3);
            AddBook("C# in Depth", "Jon Skeet", "Programming", 2);
            AddBook("Database System Concepts", "Silberschatz", "Databases", 2);
            AddBook("Introduction to Algorithms", "Cormen", "Algorithms", 1);
            AddBook("Aab-e-Hayat", "Umera Ahmed", "Urdu Novel", 2);

            RegisterMember("Ali Raza", "03001234567", "ali@example.com");
            RegisterMember("Fatima Khan", "03211234567", "fatima@example.com");

            // One overdue loan so the fine feature can be demonstrated
            _data.Loans.Add(new Loan
            {
                Id = 1, BookId = 4, MemberId = 2,
                IssueDate = DateTime.Today.AddDays(-20),
                DueDate = DateTime.Today.AddDays(-6)
            });
            _data.Books.First(b => b.Id == 4).AvailableCopies--;
            Save();
        }
    }
}
