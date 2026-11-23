using API_annons.Data;
using API_annons.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_annons.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AdsController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public AdsController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        // GET /Ads
        [HttpGet]
        public async Task<ActionResult<List<Ad>>> GetAll()
        {
            return Ok(await dbContext.Ads.ToListAsync());
        }

        // GET /Ads/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Ad>> GetOne(int id)
        {
            var ad = await dbContext.Ads.FirstOrDefaultAsync(a => a.Id == id);
            if (ad == null)
            {
                return NotFound();
            }
            return Ok(ad);
        }

        // POST /Ads
        [HttpPost]
        public async Task<ActionResult<Ad>> Create(NewAd newAd)
        {
            var ad = new Ad
            {
                Title = newAd.Title,
                Description = newAd.Description,
                Price = newAd.Price,
                Category = newAd.Category,
                Location = newAd.Location
            };

            dbContext.Ads.Add(ad);
            await dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetOne), new { id = ad.Id }, ad);
        }

        // PUT /Ads/5
        [HttpPut("{id}")]
        public async Task<ActionResult<Ad>> Update(int id, UpdateAd updatedAd)
        {
            var ad = await dbContext.Ads.FirstOrDefaultAsync(a => a.Id == id);
            if (ad == null)
            {
                return NotFound();
            }

            ad.Title = updatedAd.Title;
            ad.Description = updatedAd.Description;
            ad.Price = updatedAd.Price;
            ad.Category = updatedAd.Category;
            ad.Location = updatedAd.Location;

            await dbContext.SaveChangesAsync();
            return Ok(ad);
        }

        // DELETE /Ads/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var ad = await dbContext.Ads.FirstOrDefaultAsync(a => a.Id == id);
            if (ad == null)
            {
                return NotFound();
            }

            dbContext.Ads.Remove(ad);
            await dbContext.SaveChangesAsync();
            return NoContent();
        }
    }
}
