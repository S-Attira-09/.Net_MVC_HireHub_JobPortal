# HireHub – Job Portal (ASP.NET Core MVC, .NET 10)

A clean, modern job portal where **candidates** find and apply for jobs and **employers** post jobs and manage applicants.

## Features
- Home page with hero search, category browser, latest jobs and stats
- Job search with filters (keyword, location, category, type, experience) and paging
- Job details page with requirements, overview and similar jobs
- Register / Login with two roles (Candidate, Employer) – cookie authentication, hashed passwords
- **Candidate:** apply with PDF resume + cover letter, track application status
- **Employer:** post / edit / close / delete jobs, view applicants, download resumes, shortlist or reject
- Fully responsive UI (Bootstrap 5 + custom theme + Bootstrap Icons)

## Tech Stack
ASP.NET Core 10 MVC · C# · Entity Framework Core 10 · SQL Server LocalDB · Razor Views · Bootstrap 5

## How to run (Visual Studio 2026)
1. Open `JobPortal.slnx` in Visual Studio.
2. Press **F5**.
3. On first run the database `JobPortalDb` is created automatically in SQL Server LocalDB with demo data.

> Using the command line instead: `cd JobPortal` then `dotnet run`.

## Demo accounts
| Role      | Email                | Password  |
|-----------|----------------------|-----------|
| Employer  | employer@demo.com    | Demo@123  |
| Candidate | candidate@demo.com   | Demo@123  |

## Project structure
```
JobPortal/
├── Controllers/   Home, Jobs, Account, Dashboard
├── Models/        User, Job, JobApplication (+ ViewModels)
├── Data/          AppDbContext, DbSeeder (demo data)
├── Helpers/       UiHelper (logo colours, "2 days ago", icons)
├── Views/         Razor views for every page
└── wwwroot/       css/site.css (theme), js/site.js, uploads/resumes
```
