namespace AracKiralamaAPI.DTOs
{
    public class HomeDto
    {
        public List<CarListDto> FeaturedCars { get; set; } = new();
        public List<CategoryDto> Categories { get; set; } = new();
        public List<LocationDto> Locations { get; set; } = new();
        public List<ReviewDto> LatestReviews { get; set; } = new();
        public int TotalCars { get; set; }
        public int TotalLocations { get; set; }
        public int TotalCustomers { get; set; }
    }
}
