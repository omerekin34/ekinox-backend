using Ekinox.API.Data;
using Ekinox.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ekinox.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly EkinoxDbContext _context;

        public ProductsController(EkinoxDbContext context)
        {
            _context = context;
        }

        // =========================================
        // 1. GET: Tüm Ürünleri Getir (Vitrin)
        // =========================================
        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _context.Products.ToListAsync();
            return Ok(products);
        }

        // =========================================
        // 2. POST: Yeni Ürün Ekle (Sıfırdan)
        // =========================================
        [HttpPost]
        public async Task<IActionResult> AddProduct([FromBody] Product newProduct)
        {
            _context.Products.Add(newProduct);
            await _context.SaveChangesAsync();
            return Ok(newProduct);
        }

        // =========================================
        // 3. PUT: Var Olan Ürünü Güncelle (Düzenle)
        // =========================================
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] Product updatedProduct)
        {
            // Garson güvenlik kontrolü yapıyor: URL'deki ID ile gönderilen kolideki ID aynı mı?
            if (id != updatedProduct.Id)
            {
                return BadRequest("ID uyuşmazlığı! Yanlış ürünü düzenlemeye çalışıyorsun.");
            }

            // SQL'e "Bu ürünü bul ve üzerindeki bilgileri yenileriyle değiştir" diyoruz
            _context.Entry(updatedProduct).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Products.Any(e => e.Id == id))
                {
                    return NotFound("Düzenlenecek ürün depoda bulunamadı!");
                }
                throw;
            }

            return Ok(updatedProduct); // Güncellenmiş halini geri gönder
        }

        // =========================================
        // 4. DELETE: Ürünü Depodan Sil (Çöpe At)
        // =========================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            // Önce ürünü depoda bul
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound("Silinecek ürün zaten yok!");
            }

            // Ürünü depodan çıkar ve değişiklikleri kaydet
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Ürün başarıyla silindi." });
        }
    }
}