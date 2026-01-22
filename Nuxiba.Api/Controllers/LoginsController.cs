using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nuxiba.Api.Data;
using Nuxiba.Api.Models;

namespace Nuxiba.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LoginsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/logins
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Login>>> GetLogins()
        {
            return await _context.Logins
                .OrderBy(l => l.Fecha)
                .ToListAsync();
        }

        // POST: api/logins
        [HttpPost]
        public async Task<ActionResult<Login>> CreateLogin(Login login)
        {
            // 🔹 Validar fecha
            if (login.Fecha == default)
                return BadRequest("La fecha es obligatoria.");

            // 🔹 Validar que el usuario exista
            var userExists = await _context.Users
                .AnyAsync(u => u.Id == login.User_id);

            if (!userExists)
                return BadRequest("El usuario no existe.");

            // 🔹 Obtener último movimiento del usuario
            var lastMovement = await _context.Logins
                .Where(l => l.User_id == login.User_id)
                .OrderByDescending(l => l.Fecha)
                .FirstOrDefaultAsync();

            // 🔹 Reglas de negocio login / logout
            // Login = 1, Logout = 0

            if (login.TipoMov == 1 && lastMovement?.TipoMov == 1)
                return BadRequest("No se puede realizar dos logins consecutivos sin logout.");

            if (login.TipoMov == 0 && lastMovement?.TipoMov != 1)
                return BadRequest("No se puede realizar logout sin un login previo.");

            _context.Logins.Add(login);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetLogins), new { id = login.Id }, login);
        }

        // PUT: api/logins/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLogin(int id, Login login)
        {
            if (id != login.Id)
                return BadRequest("El ID no coincide.");

            _context.Entry(login).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/logins/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLogin(int id)
        {
            var login = await _context.Logins.FindAsync(id);
            if (login == null)
                return NotFound();

            _context.Logins.Remove(login);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
