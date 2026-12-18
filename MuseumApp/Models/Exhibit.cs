namespace MuseumApp.Models
{
    /// <summary>ЕКСПОНАТ</summary>
    public class Exhibit
    {
        public int ExhibitId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int? CreationYear { get; set; }
        public string Author { get; set; } = string.Empty;
        public string Condition { get; set; } = "Good";
        public string InventoryNumber { get; set; } = string.Empty;

        // Додатково до діаграми — для галереї з лабораторної №8
        public string PhotoUrl { get; set; } = string.Empty;
        public List<string> Tags { get; set; } = new();   // PostgreSQL: text[]

        public List<ExhibitionExhibit> ExhibitionLinks { get; set; } = new();
    }
}
