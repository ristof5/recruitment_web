using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using recruitment_web.Data;
using recruitment_web.Models;

namespace RecruitmentApp.Controllers
{
    public class ApplicationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ApplicationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // POST: Applications/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("JobId,ApplicantName,Email,WhatsAppNumber")] Application application)
        {
            // Validasi tambahan: cek apakah job masih aktif
            var job = await _context.Jobs.FindAsync(application.JobId);

            if (job == null || !job.IsActive)
            {
                TempData["ErrorMessage"] = "Maaf, lowongan ini sudah tidak tersedia.";
                return RedirectToAction("Index", "Jobs");
            }

            // Cek apakah email sudah pernah apply untuk job ini
            var existingApplication = await _context.Applications
                .FirstOrDefaultAsync(a => a.JobId == application.JobId && a.Email == application.Email);

            if (existingApplication != null)
            {
                TempData["ErrorMessage"] = "Anda sudah pernah melamar untuk posisi ini dengan email yang sama.";
                return RedirectToAction("Details", "Jobs", new { id = application.JobId });
            }

            if (ModelState.IsValid)
            {
                // Set default values
                application.Status = "Pending";
                application.AppliedDate = DateTime.Now;

                _context.Add(application);
                await _context.SaveChangesAsync();

                // Simpan data ke TempData untuk ditampilkan di halaman success
                TempData["ApplicantName"] = application.ApplicantName;
                TempData["JobTitle"] = job.Title;
                TempData["Email"] = application.Email;
                TempData["WhatsAppNumber"] = application.WhatsAppNumber;

                return RedirectToAction(nameof(Success));
            }

            // Jika validasi gagal, kembali ke halaman detail job
            TempData["ErrorMessage"] = "Terjadi kesalahan. Mohon periksa kembali data Anda.";
            return RedirectToAction("Details", "Jobs", new { id = application.JobId });
        }

        // GET: Applications/Success
        public IActionResult Success()
        {
            // Cek apakah ada data dari TempData
            if (TempData["ApplicantName"] == null)
            {
                return RedirectToAction("Index", "Jobs");
            }

            return View();
        }
    }
}