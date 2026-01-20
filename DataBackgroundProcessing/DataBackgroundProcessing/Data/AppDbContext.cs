using Microsoft.EntityFrameworkCore;

namespace DataBackgroundProcessing.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<StateStatistics> StateStatistics { get; set; }
    }
}
