using Microsoft.EntityFrameworkCore;
using recruitment_web.Helpers;
using recruitment_web.Models;


namespace recruitment_web.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSet untuk setiap table
        public DbSet<Job> Jobs { get; set; }
        public DbSet<Application> Applications { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Konfigurasi relasi Job - Application
            modelBuilder.Entity<Application>()
                .HasOne(a => a.Job)
                .WithMany(j => j.Applications)
                .HasForeignKey(a => a.JobId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed data admin default (password: admin123)
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    PasswordHash = PasswordHelper.HashPassword("admin123"),
                    Role = "Admin",
                    CreatedDate = DateTime.Now
                }
            );

            // Seed data jobs dummy
            modelBuilder.Entity<Job>().HasData(
                new Job
                {
                    Id = 1,
                    Title = "Backend Developer",
                    Description = "Mencari backend developer berpengalaman dengan .NET Core dan SQL Server. Bertanggung jawab untuk pengembangan API dan database design.",
                    Location = "Jakarta",
                    JobType = "Full-time",
                    IsActive = true,
                    CreatedDate = DateTime.Now
                },
                new Job
                {
                    Id = 2,
                    Title = "Frontend Developer",
                    Description = "Dibutuhkan frontend developer yang menguasai HTML, CSS, JavaScript, dan framework modern seperti React atau Vue.js.",
                    Location = "Bandung",
                    JobType = "Full-time",
                    IsActive = true,
                    CreatedDate = DateTime.Now
                },
                new Job
                {
                    Id = 3,
                    Title = "UI/UX Designer",
                    Description = "Mencari UI/UX Designer kreatif untuk merancang interface aplikasi web dan mobile yang user-friendly.",
                    Location = "Remote",
                    JobType = "Contract",
                    IsActive = true,
                    CreatedDate = DateTime.Now
                }
            );
        }
    }
}