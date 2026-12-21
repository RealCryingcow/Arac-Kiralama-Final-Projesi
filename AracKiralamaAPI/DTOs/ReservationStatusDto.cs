using AracKiralamaAPI.Models;

namespace AracKiralamaAPI.DTOs
{
    public class ReservationStatusDto
    {
        public ReservationStatus Status { get; set; }
        public string? AdminNote { get; set; }
    }
}
