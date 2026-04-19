using Ekinox.API.Data;
using Ekinox.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ekinox.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewsController : ControllerBase
    {
        private readonly EkinoxDbContext _context;
        public ReviewsController(EkinoxDbContext context) { _context = context; }

        // 1. Ürüne ait yorumları getir
        [HttpGet("product/{productId}")]
        public async Task<IActionResult> GetProductReviews(int productId)
        {
            var reviews = await _context.Reviews.Where(r => r.ProductId == productId && r.IsApproved).OrderByDescending(r => r.Id).ToListAsync();
            return Ok(reviews);
        }

        // 2. Kullanıcıya ait yorumları getir (Değerlendirmelerim sayfası için)
        [HttpGet("user/{email}")]
        public async Task<IActionResult> GetUserReviews(string email)
        {
            var reviews = await _context.Reviews.Where(r => r.UserEmail == email).OrderByDescending(r => r.Id).ToListAsync();
            return Ok(reviews);
        }

        // 3. Admin için TÜM yorumları getir
        [HttpGet]
        public async Task<IActionResult> GetAllReviews()
        {
            return Ok(await _context.Reviews.OrderByDescending(r => r.Id).ToListAsync());
        }

        // 4. Yeni Yorum Ekle
        [HttpPost]
        public async Task<IActionResult> AddReview([FromBody] Review review)
        {
            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
            return Ok(review);
        }

        // 5. Admin Yorum Silme
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null) return NotFound();
            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}