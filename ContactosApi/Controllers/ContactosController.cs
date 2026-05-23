using Microsoft.AspNetCore.Mvc;
using ContactosApi.Data;
using Microsoft.EntityFrameworkCore;

namespace ContactosApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ContactosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ContactosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get(
            [FromHeader(Name = "x-api-key")] string apiKey)
        {
            if (apiKey != "123456")
                return Unauthorized("API Key inválida");

            var contactos = await _context.Contactos.ToListAsync();

            return Ok(contactos);
        }
    }
}