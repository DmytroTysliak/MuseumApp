namespace MuseumApp.Models
{
    /// <summary>ЕКСПОНАТ_ВИСТАВКИ (зв'язувальна таблиця M : N)</summary>
    public class ExhibitionExhibit
    {
        public int ExhibitionId { get; set; }
        public Exhibition Exhibition { get; set; } = null!;

        public int ExhibitId { get; set; }
        public Exhibit Exhibit { get; set; } = null!;

        public int DisplayOrder { get; set; }
        public string Hall { get; set; } = string.Empty;
        public DateOnly StartDisplay { get; set; }
        public DateOnly EndDisplay { get; set; }
    }
}
