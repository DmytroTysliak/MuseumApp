using System.ComponentModel.DataAnnotations;

namespace MuseumApp.Models
{
    // ---------- Visitors (лаб. 7) ----------
    public record VisitorDto(int VisitorId, string Name, string Email, string Phone, DateTime RegistrationDate);

    public class VisitorCreateDto
    {
        [Required, StringLength(100)] public string? Name { get; set; }
        [Required, EmailAddress, StringLength(150)] public string? Email { get; set; }
        [Required, StringLength(20)] public string? Phone { get; set; }
        public DateTime? RegistrationDate { get; set; }
    }

    // ---------- Employees ----------
    public record EmployeeDto(int EmployeeId, string Name, string Email, string Role, string Login);

    public class EmployeeCreateDto
    {
        [Required, StringLength(150)] public string? Name { get; set; }
        [Required, EmailAddress, StringLength(150)] public string? Email { get; set; }
        [Required, StringLength(50)] public string? Role { get; set; }
        [Required, StringLength(100)] public string? Login { get; set; }
        [Required, MinLength(6)] public string? Password { get; set; }
    }

    // ---------- Exhibits: галерея (лаб. 8) ----------
    public record ExhibitDto(int Id, string Title, string Author, string ExhibitionPeriod, string PhotoUrl, List<string> Tags);

    public class ExhibitCreateDto
    {
        public string? Title { get; set; }
        public string? Author { get; set; }
        public string? ExhibitionPeriod { get; set; }
        public string? PhotoUrl { get; set; }
        public List<string>? Tags { get; set; }
    }

    // ---------- Exhibitions ----------
    public record ExhibitionDto(int ExhibitionId, string Title, string Description, DateOnly StartDate, DateOnly EndDate,
                                string Status, int Capacity, int? EmployeeId, int ExhibitCount);

    public record ExhibitionExhibitDto(int ExhibitId, string Name, string Author, string Hall, int DisplayOrder,
                                       DateOnly StartDisplay, DateOnly EndDisplay);

    public record ExhibitionDetailsDto(int ExhibitionId, string Title, string Description, DateOnly StartDate, DateOnly EndDate,
                                       string Status, int Capacity, int? EmployeeId, List<ExhibitionExhibitDto> Exhibits);

    public class ExhibitionCreateDto
    {
        [Required, StringLength(200)] public string? Title { get; set; }
        public string? Description { get; set; }
        [Required] public DateOnly? StartDate { get; set; }
        [Required] public DateOnly? EndDate { get; set; }
        [Range(1, 100000)] public int Capacity { get; set; }
        public int? EmployeeId { get; set; }
    }

    public class ExhibitionStatusDto
    {
        [Required] public string? Status { get; set; }
    }

    public class ExhibitionExhibitCreateDto
    {
        [Required] public int? ExhibitId { get; set; }
        [Required, StringLength(100)] public string? Hall { get; set; }
        public int DisplayOrder { get; set; }
        public DateOnly? StartDisplay { get; set; }
        public DateOnly? EndDisplay { get; set; }
    }

    public record AvailabilityDto(int ExhibitionId, DateOnly Date, int Capacity, int Booked, int Available);

    // ---------- Bookings ----------
    public record BookingDto(int BookingId, int VisitorId, int ExhibitionId, DateTime BookingDate, DateOnly VisitDate,
                             TimeOnly VisitTime, int Quantity, string Status, decimal TotalPrice);

    public class BookingCreateDto
    {
        [Required] public int? VisitorId { get; set; }
        [Required] public int? ExhibitionId { get; set; }
        [Required] public DateOnly? VisitDate { get; set; }
        [Required] public TimeOnly? VisitTime { get; set; }
        [Range(1, 100)] public int Quantity { get; set; }
    }
}
