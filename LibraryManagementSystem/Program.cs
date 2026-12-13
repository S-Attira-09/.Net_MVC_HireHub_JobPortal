using LibraryManagementSystem.Exceptions;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.UI;

// Data is saved next to the .exe in data/library.json
var storage = new JsonFileStorage(Path.Combine(AppContext.BaseDirectory, "data", "library.json"));
var library = new LibraryService(storage);
library.SeedSampleData();

Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("**********************************************");
Console.WriteLine("*        LIBRARY MANAGEMENT SYSTEM (C#)      *");
Console.WriteLine("**********************************************");
Console.ResetColor();

while (true)
{
    ConsoleHelper.Title("MAIN MENU");
    Console.WriteLine(" 1. View all books");
    Console.WriteLine(" 2. Search books");
    Console.WriteLine(" 3. Add a new book");
    Console.WriteLine(" 4. Remove a book");
    Console.WriteLine(" 5. View members");
    Console.WriteLine(" 6. Register a member");
    Console.WriteLine(" 7. Issue a book");
    Console.WriteLine(" 8. Return a book");
    Console.WriteLine(" 9. Reports");
    Console.WriteLine(" 0. Exit");

    string choice = ConsoleHelper.ReadText("\nChoose an option");
    if (choice is "0" or "") break;

    try
    {
        switch (choice)
        {
            case "1": ShowBooks(library.Books); break;
            case "2": ShowBooks(library.SearchBooks(ConsoleHelper.ReadText("Enter title, author or category"))); break;
            case "3": AddBook(); break;
            case "4": RemoveBook(); break;
            case "5": ShowMembers(); break;
            case "6": RegisterMember(); break;
            case "7": IssueBook(); break;
            case "8": ReturnBook(); break;
            case "9": ShowReports(); break;
            default: ConsoleHelper.Error("Invalid option. Please choose 0-9."); break;
        }
    }
    catch (LibraryException ex)
    {
        // Business rule broken: show a friendly message and keep running
        ConsoleHelper.Error($"Error: {ex.Message}");
    }
}

ConsoleHelper.Success("\nData saved. Goodbye!");

// ---------------- Menu actions ----------------

void ShowBooks(IEnumerable<Book> books)
{
    ConsoleHelper.Title("BOOKS");
    ConsoleHelper.Table(
        new[] { "ID", "Title", "Author", "Category", "Available" },
        books.Select(b => new[] { b.Id.ToString(), b.Title, b.Author, b.Category, $"{b.AvailableCopies}/{b.TotalCopies}" }));
}

void AddBook()
{
    ConsoleHelper.Title("ADD BOOK");
    var book = library.AddBook(
        ConsoleHelper.ReadText("Title"),
        ConsoleHelper.ReadText("Author"),
        ConsoleHelper.ReadText("Category (optional)", required: false),
        ConsoleHelper.ReadInt("Number of copies", 1, 100));
    ConsoleHelper.Success($"Book added with ID {book.Id}.");
}

void RemoveBook()
{
    ConsoleHelper.Title("REMOVE BOOK");
    library.RemoveBook(ConsoleHelper.ReadInt("Book ID", 1));
    ConsoleHelper.Success("Book removed.");
}

void ShowMembers()
{
    ConsoleHelper.Title("MEMBERS");
    ConsoleHelper.Table(
        new[] { "ID", "Name", "Phone", "Email", "Books Issued" },
        library.Members.Select(m => new[]
        {
            m.Id.ToString(), m.Name, m.Phone, m.Email,
            library.Loans.Count(l => l.MemberId == m.Id && !l.IsReturned).ToString()
        }));
}

void RegisterMember()
{
    ConsoleHelper.Title("REGISTER MEMBER");
    var member = library.RegisterMember(
        ConsoleHelper.ReadText("Full name"),
        ConsoleHelper.ReadText("Phone (e.g. 03001234567)"),
        ConsoleHelper.ReadText("Email (optional)", required: false));
    ConsoleHelper.Success($"Member registered with ID {member.Id}.");
}

void IssueBook()
{
    ConsoleHelper.Title("ISSUE BOOK");
    int bookId = ConsoleHelper.ReadInt("Book ID", 1);
    int memberId = ConsoleHelper.ReadInt("Member ID", 1);
    var loan = library.IssueBook(bookId, memberId);
    ConsoleHelper.Success($"Issued '{library.GetBook(bookId).Title}' to {library.GetMember(memberId).Name}. " +
                          $"Loan ID {loan.Id}, due on {loan.DueDate:dd MMM yyyy}.");
}

void ReturnBook()
{
    ConsoleHelper.Title("RETURN BOOK");
    ShowLoans(library.ActiveLoans());
    var loan = library.ReturnBook(ConsoleHelper.ReadInt("\nLoan ID", 1));
    if (loan.Fine > 0)
        ConsoleHelper.Warning($"Book returned late. Fine: Rs. {loan.Fine:N0}");
    else
        ConsoleHelper.Success("Book returned on time. No fine.");
}

void ShowLoans(IEnumerable<Loan> loans)
{
    ConsoleHelper.Table(
        new[] { "Loan ID", "Book", "Member", "Due Date", "Status" },
        loans.Select(l => new[]
        {
            l.Id.ToString(),
            library.FindBook(l.BookId)?.Title ?? "(removed)",
            library.FindMember(l.MemberId)?.Name ?? "(unknown)",
            l.DueDate.ToString("dd MMM yyyy"),
            l.IsOverdue ? $"OVERDUE (Rs. {l.CalculateFine(DateTime.Today):N0})" : "On time"
        }));
}

void ShowReports()
{
    ConsoleHelper.Title("REPORTS");
    Console.WriteLine($"Total books        : {library.Books.Sum(b => b.TotalCopies)} copies of {library.Books.Count} titles");
    Console.WriteLine($"Books issued now   : {library.ActiveLoans().Count}");
    Console.WriteLine($"Registered members : {library.Members.Count}");
    Console.WriteLine($"Fines collected    : Rs. {library.TotalFinesCollected():N0}");

    ConsoleHelper.Title("OVERDUE BOOKS");
    ShowLoans(library.OverdueLoans());

    ConsoleHelper.Title("MOST POPULAR BOOKS");
    ConsoleHelper.Table(
        new[] { "Title", "Times Issued" },
        library.MostPopularBooks().Select(p => new[] { p.Title, p.TimesIssued.ToString() }));
}
