namespace AracKiralamaUI.Models
{
    public class ApiMessage
    {
        public string? Message { get; set; }
        public string? Title { get; set; }
        public Dictionary<string, string[]>? Errors { get; set; }

        public string Text => Errors != null && Errors.Count > 0
            ? string.Join(" ", Errors.SelectMany(e => e.Value))
            : Message ?? Title ?? "İşlem gerçekleştirilemedi.";
    }
}
