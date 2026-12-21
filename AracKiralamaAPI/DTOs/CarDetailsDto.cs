namespace AracKiralamaAPI.DTOs
{
    public class CarDetailsDto : CarListDto
    {
        public string? Color { get; set; }
        public int Doors { get; set; }
        public int Mileage { get; set; }
        public int MinDriverAge { get; set; }
        public int MinLicenseYears { get; set; }
        public decimal Deposit { get; set; }
        public string? Description { get; set; }
        public bool HasAirConditioning { get; set; }
        public bool CanReview { get; set; }
        public bool AlreadyReviewed { get; set; }
        public List<ReviewDto> Reviews { get; set; } = new();
        public List<CarListDto> SimilarCars { get; set; } = new();
    }
}
