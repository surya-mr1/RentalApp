namespace RentalApp.Models
{
    public class Property
    {
        public int Id { get; set; }

        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Address { get; set; } = "";

        public decimal RentPerMonth { get; set; }

        public string? PropertyType { get; set; }

        public int Bedrooms { get; set; }
        public int Bathrooms { get; set; }

        public string? Amenities { get; set; }

        public DateTime? AvailableFrom { get; set; }
        public DateTime? AvailableTo { get; set; }

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? ImagePath { get; set; }

        public int OwnerId { get; set; }
    }
}