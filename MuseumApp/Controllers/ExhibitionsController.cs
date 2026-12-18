using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuseumApp.Data;
using MuseumApp.Models;

namespace MuseumApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExhibitionsController(MuseumDbContext db) : ControllerBase
    {
        // GET: api/exhibitions
        [HttpGet]
        public async Task<List<ExhibitionDto>> GetAll() =>
            await db.Exhibitions.AsNoTracking()
                .OrderBy(e => e.StartDate)
                .Select(e => new ExhibitionDto(e.ExhibitionId, e.Title, e.Description, e.StartDate, e.EndDate,
                                               e.Status, e.Capacity, e.EmployeeId, e.ExhibitLinks.Count))
                .ToListAsync();

        // GET: api/exhibitions/1
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ExhibitionDetailsDto>> GetById(int id)
        {
            var e = await db.Exhibitions.AsNoTracking()
                .Include(x => x.ExhibitLinks).ThenInclude(l => l.Exhibit)
                .FirstOrDefaultAsync(x => x.ExhibitionId == id);

            if (e is null) return NotFound(new { message = "Виставку не знайдено" });

            var exhibits = e.ExhibitLinks
                .OrderBy(l => l.DisplayOrder)
                .Select(l => new ExhibitionExhibitDto(l.ExhibitId, l.Exhibit.Name, l.Exhibit.Author, l.Hall,
                                                      l.DisplayOrder, l.StartDisplay, l.EndDisplay))
                .ToList();

            return new ExhibitionDetailsDto(e.ExhibitionId, e.Title, e.Description, e.StartDate, e.EndDate,
                                            e.Status, e.Capacity, e.EmployeeId, exhibits);
        }

        // POST: api/exhibitions
        [HttpPost]
        public async Task<ActionResult<ExhibitionDto>> Create([FromBody] ExhibitionCreateDto dto)
        {
            var start = dto.StartDate!.Value;
            var end = dto.EndDate!.Value;

            if (end < start)
                return BadRequest(new { message = "Дата завершення раніше за дату початку." });

            if (dto.EmployeeId is int empId && !await db.Employees.AnyAsync(x => x.EmployeeId == empId))
                return BadRequest(new { message = "Працівника не знайдено." });

            var exhibition = new Exhibition
            {
                Title = dto.Title!.Trim(),
                Description = dto.Description ?? "",
                StartDate = start,
                EndDate = end,
                Capacity = dto.Capacity,
                EmployeeId = dto.EmployeeId,
                Status = ExhibitionStatus.For(start, end, DateOnly.FromDateTime(DateTime.Today))
            };

            db.Exhibitions.Add(exhibition);
            await db.SaveChangesAsync();

            var result = new ExhibitionDto(exhibition.ExhibitionId, exhibition.Title, exhibition.Description,
                                           exhibition.StartDate, exhibition.EndDate, exhibition.Status,
                                           exhibition.Capacity, exhibition.EmployeeId, 0);

            return CreatedAtAction(nameof(GetById), new { id = exhibition.ExhibitionId }, result);
        }

        // POST: api/exhibitions/1/status   { "status": "Cancelled" }
        [HttpPost("{id:int}/status")]
        public async Task<IActionResult> SetStatus(int id, [FromBody] ExhibitionStatusDto dto)
        {
            if (!ExhibitionStatus.All.Contains(dto.Status))
                return BadRequest(new { message = $"Допустимі статуси: {string.Join(", ", ExhibitionStatus.All)}" });

            var exhibition = await db.Exhibitions.FindAsync(id);
            if (exhibition is null) return NotFound(new { message = "Виставку не знайдено" });

            exhibition.Status = dto.Status!;
            await db.SaveChangesAsync();
            return NoContent();
        }

        // POST: api/exhibitions/1/exhibits   (додати експонат до виставки)
        [HttpPost("{id:int}/exhibits")]
        public async Task<ActionResult<ExhibitionExhibitDto>> AddExhibit(int id, [FromBody] ExhibitionExhibitCreateDto dto)
        {
            var exhibition = await db.Exhibitions.FindAsync(id);
            if (exhibition is null) return NotFound(new { message = "Виставку не знайдено" });

            var exhibit = await db.Exhibits.FindAsync(dto.ExhibitId!.Value);
            if (exhibit is null) return NotFound(new { message = "Експонат не знайдено" });

            var start = dto.StartDisplay ?? exhibition.StartDate;
            var end = dto.EndDisplay ?? exhibition.EndDate;
            if (end < start)
                return BadRequest(new { message = "Дата завершення показу раніше за дату початку." });

            if (await db.ExhibitionExhibits.AnyAsync(l => l.ExhibitionId == id && l.ExhibitId == exhibit.ExhibitId))
                return Conflict(new { message = "Експонат уже додано до цієї виставки." });

            // Правило 2: експонат може брати участь у багатьох виставках, але в різні періоди
            var overlaps = await db.ExhibitionExhibits.AnyAsync(l =>
                l.ExhibitId == exhibit.ExhibitId && l.StartDisplay <= end && l.EndDisplay >= start);
            if (overlaps)
                return Conflict(new { message = "У цей період експонат уже бере участь в іншій виставці." });

            db.ExhibitionExhibits.Add(new ExhibitionExhibit
            {
                ExhibitionId = id,
                ExhibitId = exhibit.ExhibitId,
                Hall = dto.Hall!,
                DisplayOrder = dto.DisplayOrder,
                StartDisplay = start,
                EndDisplay = end
            });
            await db.SaveChangesAsync();

            var result = new ExhibitionExhibitDto(exhibit.ExhibitId, exhibit.Name, exhibit.Author, dto.Hall!,
                                                  dto.DisplayOrder, start, end);
            return CreatedAtAction(nameof(GetById), new { id }, result);
        }

        // GET: api/exhibitions/1/availability?date=2026-10-20
        [HttpGet("{id:int}/availability")]
        public async Task<ActionResult<AvailabilityDto>> Availability(int id, [FromQuery] DateOnly date)
        {
            var exhibition = await db.Exhibitions.AsNoTracking().FirstOrDefaultAsync(x => x.ExhibitionId == id);
            if (exhibition is null) return NotFound(new { message = "Виставку не знайдено" });

            var booked = await db.Bookings
                .Where(b => b.ExhibitionId == id && b.VisitDate == date && b.Status != BookingStatus.Cancelled)
                .SumAsync(b => (int?)b.Quantity) ?? 0;

            return new AvailabilityDto(id, date, exhibition.Capacity, booked, Math.Max(0, exhibition.Capacity - booked));
        }
    }
}
