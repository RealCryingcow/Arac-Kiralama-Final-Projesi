namespace AracKiralamaAPI.DTOs
{
    public class DashboardDto
    {
        public int TotalCars { get; set; }
        public int ActiveCars { get; set; }
        public int TotalUsers { get; set; }
        public int PendingReservations { get; set; }
        public int ActiveRentals { get; set; }
        public int TotalReservations { get; set; }
        public int UnreadMessages { get; set; }
        public int PendingReviews { get; set; }
        public decimal MonthRevenue { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
