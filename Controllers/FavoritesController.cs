using Ekinox.API.Data;
using Ekinox.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ekinox.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FavoritesController : ControllerBase
    {
        private readonly EkinoxDbContext _context;

        public FavoritesController(EkinoxDbContext context)
        {
            _context = context;
        }

        // 1. Kullanıcının Favorilerini Getir
        [HttpGet("{email}")]
        public async Task<IActionResult> GetUserFavorites(string email)
        {
            var favs = await _context.Favorites.Where(f => f.UserEmail == email).ToListAsync();
            return Ok(favs);
        }

        // 2. Akıllı Kalp Motoru (Varsa siler, yoksa ekler)
        [HttpPost]
        public async Task<IActionResult> ToggleFavorite([FromBody] Favorite req)
        {
            var existingFav = await _context.Favorites
                .FirstOrDefaultAsync(f => f.UserEmail == req.UserEmail && f.ProductId == req.ProductId);

            if (existingFav != null)
            {
                // Zaten favorilerindeyse ÇIKAR (Kalp Söndü)
                _context.Favorites.Remove(existingFav);
                await _context.SaveChangesAsync();
                return Ok(new { status = "removed" });
            }
            else
            {
                // Favorilerinde yoksa EKLE (Kalp Yandı)
                _context.Favorites.Add(req);
                await _context.SaveChangesAsync();
                return Ok(new { status = "added" });
            }
        }
    }
}