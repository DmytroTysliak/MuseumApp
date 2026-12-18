using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuseumApp.Data;
using MuseumApp.Models;

namespace MuseumApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController(MuseumDbContext db, IConfiguration config) : ControllerBase
    {
        private static BookingDto ToDto(Booking b) =>
            new(b.BookingId, b.VisitorId, b.ExhibitionId, b.BookingDate, b.VisitDate, b.VisitTime,
                b.Quantity, b.Status, b.TotalPrice);

        // GET: api/bookings?visitorId=1
        [HttpGet]
        public async Task<List<BookingDto>> GetAll([FromQuery] int? visitorId)
        {
            var query = db.Bookings.AsNoTracking().AsQueryable();
            if (visitorId is int vid) query = query.Where(b => b.VisitorId == vid);

            var items = await query.OrderBy(b => b.BookingId).ToListAsync();
            return items.Select(ToDto).ToList();
        }

        // GET: api/bookings/1
        [HttpGet("{id:int}")]
        public async Task<ActionResult<BookingDto>> GetById(int id)
        {
            var b = await db.Bookings.AsNoTracking().FirstOrDefaultAsync(x => x.BookingId == id);
            return b is null ? NotFound(new { message = "Бронювання не знайдено" }) : ToDto(b);
        }

        // POST: api/bookings
        [HttpPost]
        public async Task<ActionResult<BookingDto>> Create([FromBody] BookingCreateDto dto)
        {
            // Правило 1: бронювання належить одному відвідувачу та одній виставці
            if (!await db.Visitors.AnyAsync(v => v.VisitorId == dto.VisitorId))
                return NotFound(new { message = "Відвідувача не знайдено" });

            var exhibition = await db.Exhibitions.FirstOrDefaultAsync(x => x.ExhibitionId == dto.ExhibitionId);
            if (exhibition is null)
                return NotFound(new { message = "Виставку не знайдено" });

            if (exhibition.Status is ExhibitionStatus.Cancelled or ExhibitionStatus.Finished)
                return Conflict(new { message = "Виставка скасована або вже завершена." });

            var date = dto.VisitDate!.Value;
            if (date < exhibition.StartDate || date > exhibition.EndDate)
                return BadRequest(new { message = $"Дата візиту поза періодом виставки ({exhibition.StartDate} – {exhibition.EndDate})." });

            // Правило 3: кількість відвідувачів не повинна перевищувати місткість (рахуємо на кожну дату візиту)
            var booked = await db.Bookings
                .Where(b => b.ExhibitionId == exhibition.ExhibitionId && b.VisitDate == date && b.Status != BookingStatus.Cancelled)
                .SumAsync(b => (int?)b.Quantity) ?? 0;

            if (booked + dto.Quantity > exhibition.Capacity)
            {
                var free = Math.Max(0, exhibition.Capacity - booked);
                return Conflict(new { message = $"Недостатньо місць на {date}: вільно {free}." });
            }

            var price = config.GetValue("Museum:TicketPrice", 150m);

            var booking = new Booking
            {
                VisitorId = dto.VisitorId!.Value,
                ExhibitionId = exhibition.ExhibitionId,
                BookingDate = DateTime.UtcNow,
                VisitDate = date,
                VisitTime = dto.VisitTime!.Value,
                Quantity = dto.Quantity,
                Status = BookingStatus.Confirmed,
                TotalPrice = price * dto.Quantity
            };

            db.Bookings.Add(booking);
            await db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = booking.BookingId }, ToDto(booking));
        }

        // POST: api/bookings/1/cancel
        [HttpPost("{id:int}/cancel")]
        public async Task<ActionResult<BookingDto>> Cancel(int id)
        {
            var booking = await db.Bookings.FirstOrDefaultAsync(x => x.BookingId == id);
            if (booking is null) return NotFound(new { message = "Бронювання не знайдено" });

            booking.Status = BookingStatus.Cancelled;
            await db.SaveChangesAsync();
            return ToDto(booking);
        }
    }
}
