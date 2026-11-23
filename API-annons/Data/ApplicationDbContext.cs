using API_annons.Models;
using Microsoft.EntityFrameworkCore;

namespace API_annons.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Ad> Ads { get; set; }
    }
}
