using Microsoft.EntityFrameworkCore;

namespace EventManagementMVC.Models
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : DbContext(options)
    {
        public DbSet<Event> Events { get; set; }
    }
}