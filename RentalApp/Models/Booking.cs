namespace RentalApp.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public int PropertyId { get; set; }

        public int UserId { get; set; }

        public DateTime MoveInDate { get; set; }

        public int DurationMonths { get; set; }

        public string Status { get; set; } = "Pending";
    }
}