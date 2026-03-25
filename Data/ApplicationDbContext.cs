using Microsoft.EntityFrameworkCore;
using DevNest.Models;

namespace DevNest.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Project> Projects {get; set;}    
        public DbSet<ContactMessage> ContactMessages {get; set;}

        public DbSet<Certificate> Certificates { get; set; }
        public DbSet<Achievement> Achievements { get; set; }
        public DbSet<AboutMe> AboutMe { get; set; }
    }
}