using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuseumApp.Data;
using MuseumApp.Models;

namespace MuseumApp.Controllers
{
    [ApiController]
    [Route("api/exhibits")]
    public class ExhibitsController(MuseumDbContext db) : ControllerBase
    {
        // "01.12.2026 – 28.02.2027"
        private static readonly Regex PeriodRegex =
            new(@"^\s*(\d{2}\.\d{2}\.\d{4})\s*[–—-]\s*(\d{2}\.\d{2}\.\d{4})\s*$", RegexOptions.Compiled);

        private static string Fmt(DateOnly d) => d.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);

        private static ExhibitDto ToDto(Exhibit e)
        {
            var period = "";
            if (e.ExhibitionLinks.Count > 0)
            {
                var from = e.ExhibitionLinks.Min(l => l.StartDisplay);
                var to = e.ExhibitionLinks.Max(l => l.EndDisplay);
                period = $"{Fmt(from)} – {Fmt(to)}";
            }
            return new ExhibitDto(e.ExhibitId, e.Name, e.Author, period, e.PhotoUrl, e.Tags);
        }

        // GET: api/exhibits
        [HttpGet]
        public async Task<List<ExhibitDto>> GetAll()
        {
            var items = await db.Exhibits.AsNoTracking()
                .Include(e => e.ExhibitionLinks)
                .OrderBy(e => e.ExhibitId)
                .ToListAsync();

            return items.Select(ToDto).ToList();
        }

        // GET: api/exhibits/1
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ExhibitDto>> GetById(int id)
        {
            var e = await db.Exhibits.AsNoTracking()
                .Include(x => x.ExhibitionLinks)
                .FirstOrDefaultAsync(x => x.ExhibitId == id);

            return e is null ? NotFound(new { message = "Експонат не знайдено" }) : ToDto(e);
        }

        // POST: api/exhibits
        [HttpPost]
        public async Task<ActionResult<ExhibitDto>> Add([FromBody] ExhibitCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.Author))
                return BadRequest("Назва та автор обов'язкові.");

            var title = dto.Title.Trim();
            var author = dto.Author.Trim();
            if (title.Length > 200) return BadRequest("Назва задовга (максимум 200 символів).");
            if (author.Length > 150) return BadRequest("Ім'я автора задовге (максимум 150 символів).");

            var exhibit = new Exhibit
            {
                Name = title,
                Author = author,
                Description = "",
                Condition = "Good",
                InventoryNumber = "INV-" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(),
                PhotoUrl = dto.PhotoUrl?.Trim() ?? "",
                Tags = dto.Tags?.Where(t => !string.IsNullOrWhiteSpace(t)).Select(t => t.Trim()).ToList() ?? new()
            };

            // Якщо вказано період — створюємо виставку й прив'язуємо експонат
            if (!string.IsNullOrWhiteSpace(dto.ExhibitionPeriod))
            {
                var m = PeriodRegex.Match(dto.ExhibitionPeriod);
                if (!m.Success
                    || !DateOnly.TryParseExact(m.Groups[1].Value, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var start)
                    || !DateOnly.TryParseExact(m.Groups[2].Value, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var end))
                {
                    return BadRequest("Формат періоду: 01.12.2026 – 28.02.2027.");
                }
                if (end < start) return BadRequest("Дата завершення раніше за дату початку.");

                exhibit.ExhibitionLinks.Add(new ExhibitionExhibit
                {
                    Hall = "Головна зала",
                    DisplayOrder = 1,
                    StartDisplay = start,
                    EndDisplay = end,
                    Exhibition = new Exhibition
                    {
                        Title = $"Виставка «{title}»",
                        Description = "",
                        StartDate = start,
                        EndDate = end,
                        Capacity = 100,
                        Status = ExhibitionStatus.For(start, end, DateOnly.FromDateTime(DateTime.Today))
                    }
                });
            }

            db.Exhibits.Add(exhibit);
            await db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = exhibit.ExhibitId }, ToDto(exhibit));
        }
    }
}
