using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using recruitment_web.Data;
using recruitment_web.Models;

namespace RecruitmentApp.Controllers
{
    public class JobsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public JobsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Jobs (List semua jobs aktif)
        public async Task<IActionResult> Index(string searchTerm)
        {
            // Query jobs yang aktif
            var jobsQuery = _context.Jobs.Where(j => j.IsActive);

            // Jika ada search term, filter berdasarkan title atau location
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                jobsQuery = jobsQuery.Where(j =>
                    j.Title.Contains(searchTerm) ||
                    j.Location.Contains(searchTerm));

                ViewBag.SearchTerm = searchTerm;
            }

            // Order by terbaru
            var jobs = await jobsQuery
                .OrderByDescending(j => j.CreatedDate)
                .ToListAsync();

            return View(jobs);
        }

        // GET: Jobs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var job = await _context.Jobs
                .FirstOrDefaultAsync(m => m.Id == id && m.IsActive);

            if (job == null)
            {
                return NotFound();
            }

            return View(job);
        }
    }
}