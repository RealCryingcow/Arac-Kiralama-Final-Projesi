namespace AracKiralamaAPI.DTOs
{
    public class ReservationDto
    {
        public int Id { get; set; }
        public string ReservationNo { get; set; } = string.Empty;
        public int CarId { get; set; }
        public string? CarName { get; set; }
        public string? CarPlate { get; set; }
        public string? CarImage { get; set; }
        public string? CategoryName { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string? CustomerName { get; set; }
        public string? CustomerEmail { get; set; }
        public string? CustomerPhone { get; set; }
        public string? CustomerLicenseNo { get; set; }
        public string? PickupLocation { get; set; }
        public string? ReturnLocation { get; set; }
        public DateTime PickupDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public int TotalDays { get; set; }
        public bool ChildSeat { get; set; }
        public bool ExtraDriver { get; set; }
        public bool FullInsurance { get; set; }
        public decimal DailyPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal ExtrasPrice { get; set; }
        public decimal DropOffFee { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Note { get; set; }
        public string? AdminNote { get; set; }
        public bool CanCancel { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
