using Ekinox.API.Data;
using Ekinox.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ekinox.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactsController : ControllerBase
    {
        private readonly EkinoxDbContext _context;
        public ContactsController(EkinoxDbContext context) { _context = context; }

        // 1. Müşteriden gelen mesajı kaydet (Zaten vardı)
        [HttpPost]
        public async Task<IActionResult> SendMessage([FromBody] ContactMessage message)
        {
            if (string.IsNullOrEmpty(message.Name) || string.IsNullOrEmpty(message.Message))
                return BadRequest("Ad ve mesaj kısımları boş bırakılamaz.");

            message.CreatedAt = DateTime.Now;
            _context.ContactMessages.Add(message);
            await _context.SaveChangesAsync();

            return Ok(new { success = true });
        }

        // ==========================================
        // YENİ: Admin Paneli için tüm mesajları getir
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> GetAllMessages()
        {
            // En yeni mesaj en üstte gelsin diye "OrderByDescending" kullanıyoruz
            var messages = await _context.ContactMessages.OrderByDescending(m => m.CreatedAt).ToListAsync();
            return Ok(messages);
        }

        // ==========================================
        // YENİ: Admin Panelinden mesajı sil
        // ==========================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMessage(int id)
        {
            var message = await _context.ContactMessages.FindAsync(id);
            if (message == null) return NotFound();

            _context.ContactMessages.Remove(message);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}