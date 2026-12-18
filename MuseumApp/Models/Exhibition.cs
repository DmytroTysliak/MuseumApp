namespace MuseumApp.Models
{
    /// <summary>ВИСТАВКА</summary>
    public class Exhibition
    {
        public int ExhibitionId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string Status { get; set; } = ExhibitionStatus.Planned;
        public int Capacity { get; set; }

        // Працівник, що керує виставкою (зв'язок "керує")
        public int? EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public List<ExhibitionExhibit> ExhibitLinks { get; set; } = new();
        public List<Booking> Bookings { get; set; } = new();
    }
}
