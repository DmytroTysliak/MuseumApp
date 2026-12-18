namespace MuseumApp.Models
{
    /// <summary>ВІДВІДУВАЧ</summary>
    public class Visitor
    {
        public int VisitorId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; }

        public List<Booking> Bookings { get; set; } = new();
    }
}
