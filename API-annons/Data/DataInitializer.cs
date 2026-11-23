using API_annons.Models;
using Microsoft.EntityFrameworkCore;

namespace API_annons.Data
{
    public class DataInitializer
    {
        private readonly ApplicationDbContext dbContext;

        public DataInitializer(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public void MigrateData()
        {
            dbContext.Database.Migrate();
            SeedData();
            dbContext.SaveChanges();
        }

        private void SeedData()
        {
            if (!dbContext.Ads.Any(a => a.Title == "Begagnad cykel"))
            {
                dbContext.Ads.Add(new Ad
                {
                    Title = "Begagnad cykel",
                    Description = "Svart herrcykel, 7 växlar. Nya däck.",
                    Price = 1500m,
                    Category = "Fordon",
                    Location = "Stockholm"
                });
            }

            if (!dbContext.Ads.Any(a => a.Title == "Soffa i grått tyg"))
            {
                dbContext.Ads.Add(new Ad
                {
                    Title = "Soffa i grått tyg",
                    Description = "Tresitssoffa, fint skick. Hämtas.",
                    Price = 2500m,
                    Category = "Möbler",
                    Location = "Göteborg"
                });
            }
        }
    }
}
