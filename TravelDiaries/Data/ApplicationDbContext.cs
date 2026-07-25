using Microsoft.EntityFrameworkCore;

namespace TravelDiaries.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options)
        {
        }   

    }
}
