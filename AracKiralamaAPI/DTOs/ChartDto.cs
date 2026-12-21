namespace AracKiralamaAPI.DTOs
{
    public class ChartDto
    {
        public List<string> Labels { get; set; } = new();
        public List<decimal> Revenue { get; set; } = new();
        public List<int> Counts { get; set; } = new();
        public List<string> Categories { get; set; } = new();
        public List<int> CategoryCounts { get; set; } = new();
    }
}
