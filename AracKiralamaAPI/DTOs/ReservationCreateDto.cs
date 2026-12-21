using System.ComponentModel.DataAnnotations;

namespace AracKiralamaAPI.DTOs
{
    public class ReservationCreateDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Araç seçin.")]
        public int CarId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Alış şubesi seçin.")]
        public int PickupLocationId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "İade şubesi seçin.")]
        public int ReturnLocationId { get; set; }

        [Required(ErrorMessage = "Alış tarihi zorunludur.")]
        public DateTime PickupDate { get; set; }

        [Required(ErrorMessage = "İade tarihi zorunludur.")]
        public DateTime ReturnDate { get; set; }

        public bool ChildSeat { get; set; }
        public bool ExtraDriver { get; set; }
        public bool FullInsurance { get; set; }

        [StringLength(500)]
        public string? Note { get; set; }
    }
}
