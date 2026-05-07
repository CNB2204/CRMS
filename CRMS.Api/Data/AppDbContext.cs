using Microsoft.EntityFrameworkCore;
using CRMS.Shared;

namespace CRMS.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Car> Cars { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Rental> Rentals { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Tells SQL to use 10 total digits, 2 of them for cents (e.g. 12345678.99)
            modelBuilder.Entity<Car>()
                .Property(c => c.DailyRate)
                .HasColumnType("decimal(10,2)");

            base.OnModelCreating(modelBuilder);
        }

    }
}