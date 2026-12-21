using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AracKiralamaAPI.Models
{
    public class Reservation : BaseEntity
    {
        [Required, StringLength(20)]
        public string ReservationNo { get; set; } = string.Empty;

        public int CarId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int PickupLocationId { get; set; }
        public int ReturnLocationId { get; set; }

        public DateTime PickupDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public int TotalDays { get; set; }

        public bool ChildSeat { get; set; }
        public bool ExtraDriver { get; set; }
        public bool FullInsurance { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DailyPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Discount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ExtrasPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DropOffFee { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        public ReservationStatus Status { get; set; } = ReservationStatus.Beklemede;

        [StringLength(500)]
        public string? Note { get; set; }

        [StringLength(500)]
        public string? AdminNote { get; set; }

        public virtual Car? Car { get; set; }
        public virtual AppUser? User { get; set; }
        public virtual Location? PickupLocation { get; set; }
        public virtual Location? ReturnLocation { get; set; }
    }
}
