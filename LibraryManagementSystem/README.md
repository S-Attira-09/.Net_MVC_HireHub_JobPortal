# Library Management System (C# Console App)

A simple console application to manage books, members and book loans in a library.

## Features
- Add, view, search and remove books (search by title, author or category)
- Register members with phone validation (no duplicates)
- Issue books with rules: max 3 books per member, no new books while one is overdue, copy availability check
- Return books with automatic late fine (Rs. 20 per day after the 14-day loan period)
- Reports: total stock, books issued, fines collected, overdue list and most popular books
- All data is saved automatically to a JSON file, so it is still there next time

## Concepts used
- **OOP:** abstraction and inheritance (`Person` → `Member`), encapsulation, interfaces (`IStorage`)
- **Collections and LINQ:** `Where`, `GroupBy`, `OrderBy`, `Sum`, `Any`, `Select`
- **Exception handling:** custom `LibraryException` for business rules
- **File handling:** JSON serialization with `System.Text.Json`
- **Separation of concerns:** Models / Services / UI folders

## How to run
Open `LibraryManagementSystem.slnx` in Visual Studio and press **F5**,
or run `dotnet run` in this folder.
Sample books and members are added on the first run.

## Project structure
```
Models/       Person, Member, Book, Loan
Services/     IStorage, JsonFileStorage, LibraryService (business logic)
Exceptions/   LibraryException
UI/           ConsoleHelper (coloured output, safe input, tables)
Program.cs    Main menu
```
