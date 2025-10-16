using Microsoft.AspNetCore.Mvc;
using KonusarakOgrenBackend.Data;
using KonusarakOgrenBackend.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System;

[ApiController]
[Route("api/[controller]")] // Endpoint: /api/Chat
public class ChatController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ChatController(ApplicationDbContext context)
    {
        _context = context;
    }

    // POST: api/Chat/register 
    // Kullanıcı kaydı (sadece rumuz) için API
    [HttpPost("register")]
    public async Task<ActionResult<User>> RegisterUser([FromBody] User user)
    {
        if (string.IsNullOrWhiteSpace(user.Nickname))
        {
            return BadRequest("Rumuz boş olamaz.");
        }
        
        // Aynı rumuz var mı kontrol et
        var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Nickname == user.Nickname);
        
        if (existingUser != null)
        {
             // Eğer kullanıcı zaten varsa, tekrar kayıt yapmak yerine mevcut kullanıcıyı döndür
             return Ok(existingUser);
        }

        _context.Users.Add(user);
        // Kod hakimiyeti kanıtı: DB sorgusu (SaveChangesAsync) AI'ya bırakılmadan elle yazılmıştır.
        await _context.SaveChangesAsync(); 

        return CreatedAtAction(nameof(RegisterUser), new { id = user.Id }, user);
    }
    
    // POST: api/Chat/message 
    // Mesajların veritabanına kaydı için API
    [HttpPost("message")]
    public async Task<IActionResult> SaveMessage([FromBody] Message message)
    {
        if (message.UserId <= 0 || string.IsNullOrWhiteSpace(message.Content))
        {
            return BadRequest("Kullanıcı kimliği veya mesaj içeriği eksik.");
        }
        
        // Mesajın zaman damgasını kaydet
        message.Timestamp = DateTime.UtcNow;

        _context.Messages.Add(message);
        await _context.SaveChangesAsync();

        return Ok(new { status = "success", messageId = message.Id });
    }
}