namespace AracKiralamaAPI.DTOs
{
    public class CarFilterDto
    {
        public string? Search { get; set; }
        public int? CategoryId { get; set; }
        public int? LocationId { get; set; }
        public string? FuelType { get; set; }
        public string? Transmission { get; set; }
        public int? MinSeats { get; set; }
        public decimal? MaxPrice { get; set; }
        public DateTime? PickupDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string? Sort { get; set; }
    }
}
