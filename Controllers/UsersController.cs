using Ekinox.API.Data;
using Ekinox.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ekinox.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly EkinoxDbContext _context;

        public UsersController(EkinoxDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.Users.ToListAsync();
            return Ok(users);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] User newUser)
        {
            if (await _context.Users.AnyAsync(u => u.Email == newUser.Email))
                return BadRequest("Bu e-posta adresi zaten kullanımda!");

            newUser.RegisterDate = DateTime.Now;
            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return Ok(newUser);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email && u.Password == request.Password);
            if (user == null) return Unauthorized("E-posta veya şifre hatalı!");
            return Ok(user);
        }

        // =====================================
        // SİNSİ NOKTA (.) HATASINI ÇÖZEN YENİ KISIM (Query Parametresi)
        // =====================================

        [HttpGet("by-email")] 
        public async Task<IActionResult> GetUser([FromQuery] string email) // URL'den değil Soru İşaretinden alacak
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return NotFound("Kullanıcı bulunamadı.");
            return Ok(user);
        }

        [HttpPut("update")] 
        public async Task<IActionResult> UpdateUser([FromQuery] string email, [FromBody] User updatedUser)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return NotFound();

            user.FullName = updatedUser.FullName; 
            user.Phone = updatedUser.Phone;
            user.BirthDate = updatedUser.BirthDate;
            user.Gender = updatedUser.Gender;
            user.AddressesJson = updatedUser.AddressesJson;

            await _context.SaveChangesAsync();
            return Ok(user);
        }

        [HttpPut("update-password")] 
        public async Task<IActionResult> UpdatePassword([FromQuery] string email, [FromBody] PasswordUpdateDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return NotFound();

            if (user.Password != dto.OldPassword) 
                return BadRequest("Mevcut şifrenizi yanlış girdiniz.");

            user.Password = dto.NewPassword;
            await _context.SaveChangesAsync();
            return Ok();
        }   
    }
}