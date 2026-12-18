namespace MuseumApp.Models
{
    public static class ExhibitionStatus
    {
        public const string Planned = "Planned";
        public const string Active = "Active";
        public const string Finished = "Finished";
        public const string Cancelled = "Cancelled";

        public static readonly string[] All = { Planned, Active, Finished, Cancelled };

        public static string For(DateOnly start, DateOnly end, DateOnly today) =>
            today < start ? Planned : today > end ? Finished : Active;
    }

    public static class BookingStatus
    {
        public const string Confirmed = "Confirmed";
        public const string Cancelled = "Cancelled";
    }
}
