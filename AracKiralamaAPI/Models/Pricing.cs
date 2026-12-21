namespace AracKiralamaAPI.Models
{
    public static class Pricing
    {
        public const decimal ChildSeatPerDay = 100m;
        public const decimal ExtraDriverPerDay = 150m;
        public const decimal FullInsurancePerDay = 250m;
        public const decimal DropOffFee = 750m;

        public static decimal DiscountRate(int days) => days >= 30 ? 0.20m : days >= 7 ? 0.10m : 0m;

        public static int Days(DateTime pickup, DateTime ret) => Math.Max((int)Math.Ceiling((ret - pickup).TotalDays), 1);
    }
}
