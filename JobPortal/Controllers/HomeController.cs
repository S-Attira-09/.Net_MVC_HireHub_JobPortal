using System.Diagnostics;
using JobPortal.Data;
using JobPortal.Models;
using JobPortal.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var activeJobs = _db.Jobs.Where(j => j.IsActive);

            var model = new HomeViewModel
            {
                LatestJobs = await activeJobs.OrderByDescending(j => j.PostedOn).Take(6).ToListAsync(),
                CategoryCounts = await activeJobs.GroupBy(j => j.Category)
                    .Select(g => new { g.Key, Count = g.Count() })
                    .ToDictionaryAsync(x => x.Key, x => x.Count),
                TotalJobs = await activeJobs.CountAsync(),
                TotalCompanies = await activeJobs.Select(j => j.Company).Distinct().CountAsync(),
                TotalCandidates = await _db.Users.CountAsync(u => u.Role == Roles.Candidate)
            };
            return View(model);
        }

        public IActionResult About() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() =>
            View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
