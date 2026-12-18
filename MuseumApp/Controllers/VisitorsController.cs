using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuseumApp.Data;
using MuseumApp.Models;

namespace MuseumApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VisitorsController(MuseumDbContext db) : ControllerBase
    {
        private static VisitorDto ToDto(Visitor v) =>
            new(v.VisitorId, v.Name, v.Email, v.Phone, v.RegistrationDate);

        // GET: api/visitors
        [HttpGet]
        public async Task<List<VisitorDto>> GetAll() =>
            await db.Visitors.AsNoTracking()
                .OrderBy(v => v.VisitorId)
                .Select(v => new VisitorDto(v.VisitorId, v.Name, v.Email, v.Phone, v.RegistrationDate))
                .ToListAsync();

        // GET: api/visitors/1
        [HttpGet("{id:int}")]
        public async Task<ActionResult<VisitorDto>> GetVisitor(int id)
        {
            var visitor = await db.Visitors.AsNoTracking().FirstOrDefaultAsync(v => v.VisitorId == id);

            if (visitor == null)
            {
                return NotFound(new { message = "Відвідувача не знайдено" });
            }

            return Ok(ToDto(visitor));
        }

        // POST: api/visitors
        [HttpPost]
        public async Task<ActionResult<VisitorDto>> CreateVisitor([FromBody] VisitorCreateDto dto)
        {
            if (await db.Visitors.AnyAsync(v => v.Email == dto.Email))
            {
                return Conflict(new { message = "Відвідувач з таким email вже існує" });
            }

            // Npgsql (timestamptz) приймає лише UTC
            var registered = dto.RegistrationDate is null || dto.RegistrationDate == default(DateTime)
                ? DateTime.UtcNow
                : dto.RegistrationDate.Value.Kind == DateTimeKind.Utc
                    ? dto.RegistrationDate.Value
                    : DateTime.SpecifyKind(dto.RegistrationDate.Value, DateTimeKind.Utc);

            var visitor = new Visitor
            {
                Name = dto.Name!,
                Email = dto.Email!,
                Phone = dto.Phone!,
                RegistrationDate = registered
            };

            db.Visitors.Add(visitor);
            await db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetVisitor), new { id = visitor.VisitorId }, ToDto(visitor));
        }
    }
}
