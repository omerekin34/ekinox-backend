using Ekinox.API.Data;
using Ekinox.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ekinox.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly EkinoxDbContext _context;

        public OrdersController(EkinoxDbContext context)
        {
            _context = context;
        }

        // =========================================
        // 1. GET: Admin paneli için tüm siparişleri getir
        // =========================================
        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            // Siparişleri en yeniden en eskiye doğru sıralayarak getir
            var orders = await _context.Orders.OrderByDescending(o => o.OrderDate).ToListAsync();
            return Ok(orders);
        }

        // =========================================
        // 2. POST: Müşterinin sepeti onaylaması (Yeni Sipariş)
        // =========================================
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] Order newOrder)
        {
            // Rastgele havalı bir sipariş kodu oluştur (Örn: EKX-4921)
            Random rnd = new Random();
            newOrder.OrderCode = "EKX-" + rnd.Next(1000, 9999).ToString();
            newOrder.OrderDate = DateTime.Now;
            newOrder.Status = "Sipariş Alındı"; // Güvenlik için durumu sıfırla

            _context.Orders.Add(newOrder);
            await _context.SaveChangesAsync();

            return Ok(newOrder);
        }

        // =========================================
        // 3. PUT: Admin panelinden kargo durumunu güncelleme
        // =========================================
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] string newStatus)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound("Sipariş bulunamadı!");

            order.Status = newStatus;
            await _context.SaveChangesAsync();

            return Ok(order);
        }
    }
}