using System.Security.Claims;
using JobPortal.Data;
using JobPortal.Models;
using JobPortal.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Controllers
{
    public class JobsController : Controller
    {
        private const int PageSize = 6;
        private const long MaxResumeBytes = 2 * 1024 * 1024; // 2 MB

        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public JobsController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET: /Jobs  (search + filters + paging)
        public async Task<IActionResult> Index(JobSearchViewModel search)
        {
            var query = _db.Jobs.Where(j => j.IsActive).AsQueryable();

            // Every word typed must appear somewhere in the job
            // e.g. "developer lahore" or "C# fresher" both work
            if (!string.IsNullOrWhiteSpace(search.Keyword))
            {
                var words = search.Keyword.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                foreach (var word in words)
                {
                    query = query.Where(j => j.Title.Contains(word) ||
                                             j.Company.Contains(word) ||
                                             j.Location.Contains(word) ||
                                             j.Category.Contains(word) ||
                                             j.JobType.Contains(word) ||
                                             j.Experience.Contains(word) ||
                                             j.Description.Contains(word) ||
                                             j.Requirements.Contains(word));
                }
            }
            if (!string.IsNullOrWhiteSpace(search.Location))
            {
                var location = search.Location.Trim();
                query = query.Where(j => j.Location.Contains(location));
            }
            if (!string.IsNullOrWhiteSpace(search.Category))
                query = query.Where(j => j.Category == search.Category);
            if (!string.IsNullOrWhiteSpace(search.JobType))
                query = query.Where(j => j.JobType == search.JobType);
            if (!string.IsNullOrWhiteSpace(search.Experience))
                query = query.Where(j => j.Experience == search.Experience);

            search.TotalResults = await query.CountAsync();
            search.TotalPages = (int)Math.Ceiling(search.TotalResults / (double)PageSize);
            search.Page = Math.Clamp(search.Page, 1, Math.Max(1, search.TotalPages));

            search.Jobs = await query.OrderByDescending(j => j.PostedOn)
                .Skip((search.Page - 1) * PageSize).Take(PageSize).ToListAsync();

            return View(search);
        }

        // GET: /Jobs/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var job = await _db.Jobs.Include(j => j.Applications).FirstOrDefaultAsync(j => j.Id == id);
            if (job == null) return NotFound();

            if (User.IsInRole(Roles.Candidate))
                ViewBag.AlreadyApplied = job.Applications.Any(a => a.CandidateId == CurrentUserId);

            ViewBag.SimilarJobs = await _db.Jobs
                .Where(j => j.IsActive && j.Category == job.Category && j.Id != job.Id)
                .OrderByDescending(j => j.PostedOn).Take(3).ToListAsync();

            return View(job);
        }

        // ---------- Employer: create / edit / delete ----------

        [Authorize(Roles = Roles.Employer)]
        public IActionResult Create() => View(new Job());

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = Roles.Employer)]
        public async Task<IActionResult> Create(Job job)
        {
            ModelState.Remove(nameof(Job.Employer));
            if (!ModelState.IsValid) return View(job);

            job.EmployerId = CurrentUserId;
            job.PostedOn = DateTime.Now;
            job.IsActive = true;
            _db.Jobs.Add(job);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Job posted successfully!";
            return RedirectToAction("Index", "Dashboard");
        }

        [Authorize(Roles = Roles.Employer)]
        public async Task<IActionResult> Edit(int id)
        {
            var job = await _db.Jobs.FirstOrDefaultAsync(j => j.Id == id && j.EmployerId == CurrentUserId);
            return job == null ? NotFound() : View(job);
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = Roles.Employer)]
        public async Task<IActionResult> Edit(int id, Job form)
        {
            var job = await _db.Jobs.FirstOrDefaultAsync(j => j.Id == id && j.EmployerId == CurrentUserId);
            if (job == null) return NotFound();

            ModelState.Remove(nameof(Job.Employer));
            if (!ModelState.IsValid) return View(form);

            job.Title = form.Title;
            job.Company = form.Company;
            job.Location = form.Location;
            job.JobType = form.JobType;
            job.Category = form.Category;
            job.Salary = form.Salary;
            job.Experience = form.Experience;
            job.Description = form.Description;
            job.Requirements = form.Requirements;
            job.IsActive = form.IsActive;
            await _db.SaveChangesAsync();

            TempData["Success"] = "Job updated successfully!";
            return RedirectToAction("Index", "Dashboard");
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = Roles.Employer)]
        public async Task<IActionResult> Delete(int id)
        {
            var job = await _db.Jobs.FirstOrDefaultAsync(j => j.Id == id && j.EmployerId == CurrentUserId);
            if (job == null) return NotFound();

            _db.Jobs.Remove(job);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Job deleted.";
            return RedirectToAction("Index", "Dashboard");
        }

        // ---------- Candidate: apply ----------

        [Authorize(Roles = Roles.Candidate)]
        public async Task<IActionResult> Apply(int id)
        {
            var job = await _db.Jobs.FindAsync(id);
            if (job == null || !job.IsActive) return NotFound();

            if (await _db.Applications.AnyAsync(a => a.JobId == id && a.CandidateId == CurrentUserId))
            {
                TempData["Error"] = "You have already applied for this job.";
                return RedirectToAction(nameof(Details), new { id });
            }

            return View(new ApplyViewModel { JobId = job.Id, JobTitle = job.Title, Company = job.Company });
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = Roles.Candidate)]
        public async Task<IActionResult> Apply(ApplyViewModel model)
        {
            var job = await _db.Jobs.FindAsync(model.JobId);
            if (job == null || !job.IsActive) return NotFound();
            model.JobTitle = job.Title;
            model.Company = job.Company;

            if (await _db.Applications.AnyAsync(a => a.JobId == job.Id && a.CandidateId == CurrentUserId))
            {
                TempData["Error"] = "You have already applied for this job.";
                return RedirectToAction(nameof(Details), new { id = job.Id });
            }

            if (model.Resume != null)
            {
                if (!Path.GetExtension(model.Resume.FileName).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
                    ModelState.AddModelError(nameof(model.Resume), "Only PDF files are allowed.");
                else if (model.Resume.Length > MaxResumeBytes)
                    ModelState.AddModelError(nameof(model.Resume), "File size must be under 2 MB.");
            }
            if (!ModelState.IsValid) return View(model);

            // Save resume with a unique file name
            var folder = Path.Combine(_env.WebRootPath, "uploads", "resumes");
            Directory.CreateDirectory(folder);
            var fileName = $"{Guid.NewGuid()}.pdf";
            await using (var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create))
                await model.Resume!.CopyToAsync(stream);

            _db.Applications.Add(new JobApplication
            {
                JobId = job.Id,
                CandidateId = CurrentUserId,
                Phone = model.Phone,
                CoverLetter = model.CoverLetter,
                ResumePath = $"/uploads/resumes/{fileName}"
            });
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Application sent to {job.Company}. Good luck!";
            return RedirectToAction("Index", "Dashboard");
        }
    }
}
