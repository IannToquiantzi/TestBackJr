using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nuxiba.Api.Data;
using System.Text;

namespace Nuxiba.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("hours-csv")]
        public async Task<IActionResult> GetHoursWorkedCsv()
        {
            // =========================
            // PASO 1: Login / Logout
            // =========================
            var sesiones = await (
                from l in _context.CcLogLogin
                let next = _context.CcLogLogin
                    .Where(x => x.User_id == l.User_id && x.Fecha > l.Fecha)
                    .OrderBy(x => x.Fecha)
                    .FirstOrDefault()
                where l.TipoMov == 1 && next.TipoMov == 0
                select new
                {
                    l.User_id,
                    Segundos = EF.Functions.DateDiffSecond(l.Fecha, next.Fecha)
                }
            ).ToListAsync();

            var horasPorUsuario = sesiones
                .GroupBy(x => x.User_id)
                .Select(g => new
                {
                    UserId = g.Key,
                    TotalHoras = g.Sum(x => x.Segundos) / 3600.0
                })
                .ToList();

            // =========================
            // PASO 2: Usuarios
            // =========================
            var usuarios = await _context.CcUsers
                .Select(u => new
                {
                    u.Id,
                    u.Login,
                    Area = "SIN ÁREA" // porque no existe la tabla real
                })
                .ToListAsync();

            // =========================
            // PASO 3: Join en memoria
            // =========================
            var data = (
                from u in usuarios
                join h in horasPorUsuario on u.Id equals h.UserId
                select new
                {
                    u.Login,
                    NombreCompleto = u.Login,
                    u.Area,
                    Horas = Math.Round(h.TotalHoras, 2)
                }
            ).ToList();

            // =========================
            // PASO 4: CSV
            // =========================
            var sb = new StringBuilder();
            sb.AppendLine("Login,Nombre Completo,Área,Horas Trabajadas");

            foreach (var r in data)
            {
                sb.AppendLine($"{r.Login},{r.NombreCompleto},{r.Area},{r.Horas}");
            }

            return File(
                Encoding.UTF8.GetBytes(sb.ToString()),
                "text/csv",
                "reporte_horas_trabajadas.csv"
            );
        }
    }
}
