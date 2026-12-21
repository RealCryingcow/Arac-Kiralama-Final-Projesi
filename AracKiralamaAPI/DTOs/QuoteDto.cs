namespace AracKiralamaAPI.DTOs
{
    public class QuoteDto
    {
        public bool Available { get; set; }
        public string Message { get; set; } = string.Empty;
        public int Days { get; set; }
        public decimal DailyPrice { get; set; }
        public decimal BaseTotal { get; set; }
        public decimal DiscountRate { get; set; }
        public decimal Discount { get; set; }
        public decimal Extras { get; set; }
        public decimal DropOffFee { get; set; }
        public decimal Total { get; set; }
        public decimal Deposit { get; set; }
    }
}
