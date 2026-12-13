using System.Security.Claims;
using JobPortal.Data;
using JobPortal.Models;
using JobPortal.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _db;

        public DashboardController(AppDbContext db) => _db = db;

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // Sends each user to the right dashboard based on their role
        public IActionResult Index() =>
            User.IsInRole(Roles.Employer)
                ? RedirectToAction(nameof(Employer))
                : RedirectToAction(nameof(MyApplications));

        [Authorize(Roles = Roles.Employer)]
        public async Task<IActionResult> Employer()
        {
            var jobs = await _db.Jobs.Include(j => j.Applications)
                .Where(j => j.EmployerId == CurrentUserId)
                .OrderByDescending(j => j.PostedOn).ToListAsync();

            var model = new EmployerDashboardViewModel
            {
                Jobs = jobs,
                ActiveJobs = jobs.Count(j => j.IsActive),
                TotalApplications = jobs.Sum(j => j.Applications.Count),
                Shortlisted = jobs.Sum(j => j.Applications.Count(a => a.Status == ApplicationStatus.Shortlisted))
            };
            return View(model);
        }

        [Authorize(Roles = Roles.Employer)]
        public async Task<IActionResult> Applicants(int id)
        {
            var job = await _db.Jobs
                .Include(j => j.Applications).ThenInclude(a => a.Candidate)
                .FirstOrDefaultAsync(j => j.Id == id && j.EmployerId == CurrentUserId);
            return job == null ? NotFound() : View(job);
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = Roles.Employer)]
        public async Task<IActionResult> UpdateStatus(int applicationId, string status)
        {
            var app = await _db.Applications.Include(a => a.Job)
                .FirstOrDefaultAsync(a => a.Id == applicationId && a.Job!.EmployerId == CurrentUserId);
            if (app == null || !ApplicationStatus.All.Contains(status)) return NotFound();

            app.Status = status;
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Application marked as {status}.";
            return RedirectToAction(nameof(Applicants), new { id = app.JobId });
        }

        [Authorize(Roles = Roles.Candidate)]
        public async Task<IActionResult> MyApplications()
        {
            var apps = await _db.Applications.Include(a => a.Job)
                .Where(a => a.CandidateId == CurrentUserId)
                .OrderByDescending(a => a.AppliedOn).ToListAsync();
            return View(apps);
        }
    }
}
