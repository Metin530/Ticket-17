using Microsoft.EntityFrameworkCore;
using TICKET_17.Models;
namespace TICKET_17.DAL
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }
        public DbSet<Worker> Workers { get; set; }
        public DbSet<Designation> Designations { get; set; }
    }
}
