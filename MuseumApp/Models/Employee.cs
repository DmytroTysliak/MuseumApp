namespace MuseumApp.Models
{
    /// <summary>ПРАЦІВНИК_МУЗЕЮ</summary>
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Login { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        /// <summary>Виставки, якими керує працівник (1 : N).</summary>
        public List<Exhibition> Exhibitions { get; set; } = new();
    }
}
