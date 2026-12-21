namespace AracKiralamaAPI.DTOs
{
    public class CarListDto
    {
        public int Id { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Plate { get; set; } = string.Empty;
        public string FuelType { get; set; } = string.Empty;
        public string Transmission { get; set; } = string.Empty;
        public int Seats { get; set; }
        public int LuggageCount { get; set; }
        public decimal DailyPrice { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; }
        public bool IsFeatured { get; set; }
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public int LocationId { get; set; }
        public string? LocationName { get; set; }
        public double Rating { get; set; }
        public int ReviewCount { get; set; }
    }
}
