namespace MuseumApp.Models
{
    /// <summary>БРОНЮВАННЯ</summary>
    public class Booking
    {
        public int BookingId { get; set; }

        public int VisitorId { get; set; }
        public Visitor Visitor { get; set; } = null!;

        public int ExhibitionId { get; set; }
        public Exhibition Exhibition { get; set; } = null!;

        public DateTime BookingDate { get; set; }
        public DateOnly VisitDate { get; set; }
        public TimeOnly VisitTime { get; set; }
        public int Quantity { get; set; }
        public string Status { get; set; } = BookingStatus.Confirmed;
        public decimal TotalPrice { get; set; }
    }
}
