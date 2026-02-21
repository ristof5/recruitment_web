using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using recruitment_web.Data;
using recruitment_web.Helpers;
using recruitment_web.Models;

namespace RecruitmentApp.Controllers
{      
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Login
        [HttpGet]
        public IActionResult Login()
        {
            // Jika sudah login, redirect ke dashboard
            if (HttpContext.Session.GetString("AdminUsername") != null)
            {
                return RedirectToAction("Dashboard");
            }

            return View();
        }

        // POST: Admin/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.ErrorMessage = "Username dan password wajib diisi.";
                return View();
            }

            // Cari user berdasarkan username
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
            {
                ViewBag.ErrorMessage = "Username atau password salah.";
                return View();
            }

            // Verify password
            if (!PasswordHelper.VerifyPassword(password, user.PasswordHash))
            {
                ViewBag.ErrorMessage = "Username atau password salah.";
                return View();
            }

            // Set session
            HttpContext.Session.SetString("AdminUsername", user.Username);
            HttpContext.Session.SetInt32("AdminId", user.Id);
            HttpContext.Session.SetString("AdminRole", user.Role);

            TempData["SuccessMessage"] = $"Selamat datang, {user.Username}!";

            return RedirectToAction("Dashboard");
        }

        // GET: Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            // Cek apakah sudah login
            var username = HttpContext.Session.GetString("AdminUsername");
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login");
            }

            // Ambil statistik
            ViewBag.TotalJobs = await _context.Jobs.CountAsync();
            ViewBag.ActiveJobs = await _context.Jobs.CountAsync(j => j.IsActive);
            ViewBag.TotalApplications = await _context.Applications.CountAsync();
            ViewBag.PendingApplications = await _context.Applications.CountAsync(a => a.Status == "Pending");

            ViewBag.AdminUsername = username;

            return View();
        }

        // ============================================
        // JOB MANAGEMENT
        // ============================================

        // GET: Admin/ManageJobs
        public async Task<IActionResult> ManageJobs()
        {
            // Cek login
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUsername")))
            {
                return RedirectToAction("Login");
            }

            var jobs = await _context.Jobs
                .OrderByDescending(j => j.CreatedDate)
                .ToListAsync();

            ViewBag.AdminUsername = HttpContext.Session.GetString("AdminUsername");

            return View(jobs);
        }

        // GET: Admin/CreateJob
        public IActionResult CreateJob()
        {
            // Cek login
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUsername")))
            {
                return RedirectToAction("Login");
            }

            ViewBag.AdminUsername = HttpContext.Session.GetString("AdminUsername");
            return View();
        }

        // POST: Admin/CreateJob
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateJob([Bind("Title,Description,Location,JobType")] Job job)
        {
            // Cek login
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUsername")))
            {
                return RedirectToAction("Login");
            }

            if (ModelState.IsValid)
            {
                job.IsActive = true;
                job.CreatedDate = DateTime.Now;

                _context.Add(job);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Lowongan '{job.Title}' berhasil dibuat!";
                return RedirectToAction(nameof(ManageJobs));
            }

            ViewBag.AdminUsername = HttpContext.Session.GetString("AdminUsername");
            return View(job);
        }

        // GET: Admin/EditJob/5
        public async Task<IActionResult> EditJob(int? id)
        {
            // Cek login
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUsername")))
            {
                return RedirectToAction("Login");
            }

            if (id == null)
            {
                return NotFound();
            }

            var job = await _context.Jobs.FindAsync(id);

            if (job == null)
            {
                return NotFound();
            }

            ViewBag.AdminUsername = HttpContext.Session.GetString("AdminUsername");
            return View(job);
        }

        // POST: Admin/EditJob/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditJob(int id, [Bind("Id,Title,Description,Location,JobType,IsActive,CreatedDate,ClosedDate")] Job job)
        {
            // Cek login
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUsername")))
            {
                return RedirectToAction("Login");
            }

            if (id != job.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(job);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = $"Lowongan '{job.Title}' berhasil diupdate!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!JobExists(job.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(ManageJobs));
            }

            ViewBag.AdminUsername = HttpContext.Session.GetString("AdminUsername");
            return View(job);
        }

        // POST: Admin/DeleteJob/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteJob(int id)
        {
            // Cek login
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUsername")))
            {
                return RedirectToAction("Login");
            }

            var job = await _context.Jobs.FindAsync(id);

            if (job != null)
            {
                _context.Jobs.Remove(job);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Lowongan '{job.Title}' berhasil dihapus!";
            }

            return RedirectToAction(nameof(ManageJobs));
        }

        // POST: Admin/CloseJob/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CloseJob(int id)
        {
            // Cek login
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUsername")))
            {
                return RedirectToAction("Login");
            }

            var job = await _context.Jobs.FindAsync(id);

            if (job != null)
            {
                job.IsActive = false;
                job.ClosedDate = DateTime.Now;

                _context.Update(job);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Lowongan '{job.Title}' berhasil ditutup!";
            }

            return RedirectToAction(nameof(ManageJobs));
        }

        // Helper method
        private bool JobExists(int id)
        {
            return _context.Jobs.Any(e => e.Id == id);
        }

        // ============================================
        // APPLICATION MANAGEMENT
        // ============================================

        // GET: Admin/ManageApplications
        public async Task<IActionResult> ManageApplications(int? jobId, string status)
        {
            // Cek login
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUsername")))
            {
                return RedirectToAction("Login");
            }

            // Query applications dengan include Job
            var applicationsQuery = _context.Applications
                .Include(a => a.Job)
                .AsQueryable();

            // Filter by Job ID
            if (jobId.HasValue && jobId.Value > 0)
            {
                applicationsQuery = applicationsQuery.Where(a => a.JobId == jobId.Value);
                ViewBag.SelectedJobId = jobId.Value;
            }

            // Filter by Status
            if (!string.IsNullOrEmpty(status))
            {
                applicationsQuery = applicationsQuery.Where(a => a.Status == status);
                ViewBag.SelectedStatus = status;
            }

            // Order by terbaru
            var applications = await applicationsQuery
                .OrderByDescending(a => a.AppliedDate)
                .ToListAsync();

            // Get list jobs untuk dropdown filter
            ViewBag.Jobs = await _context.Jobs
                .OrderBy(j => j.Title)
                .ToListAsync();

            ViewBag.AdminUsername = HttpContext.Session.GetString("AdminUsername");

            return View(applications);
        }

        // POST: Admin/UpdateApplicationStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateApplicationStatus(int id, string status, string notes)
        {
            // Cek login
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUsername")))
            {
                return RedirectToAction("Login");
            }

            var application = await _context.Applications
                .Include(a => a.Job)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (application == null)
            {
                TempData["ErrorMessage"] = "Lamaran tidak ditemukan.";
                return RedirectToAction(nameof(ManageApplications));
            }

            // Update status dan notes
            application.Status = status;

            if (!string.IsNullOrEmpty(notes))
            {
                application.Notes = notes;
            }

            _context.Update(application);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Status lamaran {application.ApplicantName} berhasil diupdate menjadi '{status}'!";

            return RedirectToAction(nameof(ManageApplications));
        }

        // POST: Admin/DeleteApplication
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteApplication(int id)
        {
            // Cek login
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUsername")))
            {
                return RedirectToAction("Login");
            }

            var application = await _context.Applications.FindAsync(id);

            if (application != null)
            {
                _context.Applications.Remove(application);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Lamaran {application.ApplicantName} berhasil dihapus!";
            }

            return RedirectToAction(nameof(ManageApplications));
        }

        // POST: Admin/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["SuccessMessage"] = "Anda telah berhasil logout.";
            return RedirectToAction("Login");
        }
    }
}