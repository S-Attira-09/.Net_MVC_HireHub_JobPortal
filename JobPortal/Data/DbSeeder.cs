using JobPortal.Models;
using Microsoft.AspNetCore.Identity;

namespace JobPortal.Data
{
    /// <summary>Creates the database (if missing) and fills it with demo data on first run.</summary>
    public static class DbSeeder
    {
        public static void Seed(AppDbContext db)
        {
            db.Database.EnsureCreated();
            if (db.Users.Any()) return;

            var hasher = new PasswordHasher<User>();

            var employer = new User { FullName = "TechNova HR", Email = "employer@demo.com", Role = Roles.Employer };
            employer.PasswordHash = hasher.HashPassword(employer, "Demo@123");

            var candidate = new User { FullName = "Ali Raza", Email = "candidate@demo.com", Role = Roles.Candidate };
            candidate.PasswordHash = hasher.HashPassword(candidate, "Demo@123");

            db.Users.AddRange(employer, candidate);
            db.SaveChanges();

            var now = DateTime.Now;
            db.Jobs.AddRange(
                NewJob(employer, "Junior .NET Developer", "TechNova Solutions", "Lahore", "Full Time", "IT & Software", "Rs. 70,000 - 90,000 / month", "Fresher", now.AddDays(-1),
                    "Join our product team to build modern web applications using ASP.NET Core MVC, Entity Framework and SQL Server. You will work alongside senior developers, write clean code and learn industry best practices.",
                    "Good knowledge of C# and OOP\nBasics of ASP.NET Core MVC\nSQL queries and joins\nHTML, CSS, JavaScript\nGood communication skills"),
                NewJob(employer, "Frontend Developer Intern", "PixelCraft Studio", "Remote", "Internship", "IT & Software", "Rs. 30,000 / month", "Fresher", now.AddDays(-2),
                    "A 6-month paid internship building responsive user interfaces. Strong performers receive a full-time offer.",
                    "HTML5, CSS3, Bootstrap\nJavaScript fundamentals\nEye for good design\nGit basics"),
                NewJob(employer, "Associate Software Engineer", "Indus Codeworks", "Karachi", "Full Time", "IT & Software", "Rs. 80,000 - 1,10,000 / month", "Fresher", now.AddDays(-2),
                    "Work on enterprise web applications for local and international clients in a friendly, learning-focused team.",
                    "BS Computer Science / Software Engineering\nC#, Java or Python\nDatabase fundamentals\nProblem-solving skills"),
                NewJob(employer, "UI/UX Designer", "Designify", "Islamabad", "Full Time", "Design", "Rs. 80,000 - 1,20,000 / month", "0-1 Years", now.AddDays(-3),
                    "Design intuitive and beautiful experiences for web and mobile products used by thousands of customers.",
                    "Figma or Adobe XD\nPortfolio of design work\nUnderstanding of user research\nWireframing and prototyping"),
                NewJob(employer, "Data Analyst Trainee", "InsightEdge Analytics", "Karachi", "Full Time", "Data Science", "Rs. 60,000 - 85,000 / month", "Fresher", now.AddDays(-4),
                    "Help business teams make better decisions by cleaning, analysing and visualising data.",
                    "Excel and SQL\nBasic Python or Power BI\nStrong analytical thinking\nStatistics fundamentals"),
                NewJob(employer, "Digital Marketing Executive", "GrowthHive", "Lahore", "Full Time", "Marketing", "Rs. 50,000 - 70,000 / month", "0-1 Years", now.AddDays(-5),
                    "Plan and run social media, SEO and email campaigns for fast-growing brands.",
                    "Knowledge of SEO and social media\nGood writing skills\nGoogle Analytics basics\nCreative mindset"),
                NewJob(employer, "Software Tester (SQA)", "QualityFirst Labs", "Rawalpindi", "Full Time", "IT & Software", "Rs. 55,000 - 75,000 / month", "Fresher", now.AddDays(-6),
                    "Test web applications manually and with automation tools to ensure a bug-free product.",
                    "Understanding of SDLC and STLC\nManual testing concepts\nBasics of Selenium is a plus\nAttention to detail"),
                NewJob(employer, "HR Officer", "PeopleFirst Consulting", "Islamabad", "Full Time", "HR", "Rs. 50,000 - 65,000 / month", "Fresher", now.AddDays(-7),
                    "Source, screen and schedule candidates for our IT and non-IT clients.",
                    "Excellent communication\nBBA / MBA in HR preferred\nMS Office\nPeople skills"),
                NewJob(employer, "Business Development Associate", "SalesSphere", "Remote", "Remote", "Sales", "Rs. 60,000 + commission", "Fresher", now.AddDays(-8),
                    "Connect with potential customers, understand their needs and help them choose the right product.",
                    "Fluent English and Urdu\nConfidence on calls\nTarget-oriented attitude\nAny graduate"),
                NewJob(employer, "Accounts Assistant", "FinTrust Services", "Faisalabad", "Part Time", "Finance", "Rs. 35,000 - 45,000 / month", "Fresher", now.AddDays(-9),
                    "Assist the finance team with bookkeeping, invoices and tax filings.",
                    "B.Com or equivalent\nQuickBooks / Excel knowledge\nBasic accounting concepts"),
                NewJob(employer, "PHP / Laravel Developer", "WebNest", "Multan", "Full Time", "IT & Software", "Rs. 60,000 - 80,000 / month", "0-1 Years", now.AddDays(-10),
                    "Build and maintain websites and web apps for local businesses using Laravel and MySQL.",
                    "PHP and Laravel basics\nMySQL\nHTML, CSS, JavaScript\nGit"),
                NewJob(employer, "Customer Support Representative", "ConnectPlus", "Peshawar", "Full Time", "Sales", "Rs. 45,000 - 55,000 / month", "Fresher", now.AddDays(-11),
                    "Help customers over phone, email and chat and make sure every query is resolved quickly.",
                    "Good communication in English and Urdu\nBasic computer skills\nPatience and a positive attitude")
            );
            db.SaveChanges();
        }

        private static Job NewJob(User employer, string title, string company, string location, string type, string category,
            string salary, string exp, DateTime posted, string desc, string req) => new()
        {
            Title = title, Company = company, Location = location, JobType = type, Category = category,
            Salary = salary, Experience = exp, PostedOn = posted, Description = desc, Requirements = req,
            EmployerId = employer.Id
        };
    }
}
