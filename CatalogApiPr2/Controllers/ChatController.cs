using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CatalogApi.Server.Data;

namespace CatalogApi.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly CatalogApiDbContext _context;

        public ChatController(CatalogApiDbContext context)
        {
            _context = context;
        }

        // Возвращает последние 50 сохраненных сообщений из БД
        [HttpGet("history")]
        public async Task<IActionResult> GetHistory()
        {
            var messages = await _context.ChatMessages
                .OrderByDescending(m => m.Id)
                .Take(50)
                .OrderBy(m => m.Id)
                .ToListAsync();

            return Ok(messages);
        }
    }
}