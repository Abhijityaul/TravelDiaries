
using Microsoft.EntityFrameworkCore;
using TravelDiaries.Models;

namespace TravelDiaries.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options)
        {
        }   

        public DbSet<User> Users { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<VisitedCountry> UserVisitedCountries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<VisitedCountry>()
                .HasOne(uvc => uvc.User)
                .WithMany(u => u.VisitedCountries)
                .HasForeignKey(uvc => uvc.UserId);
        }
    }
}
