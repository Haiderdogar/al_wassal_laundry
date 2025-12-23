namespace MyApp.DTOs
{
    public class PaymentRequest
    {
        public int UserId { get; set; }
        public string PackageTitle { get; set; } = "";
        public string PackagePrice { get; set; } = "";
        public string PackageWeight { get; set; } = "";
        public string? PaymentIntentId { get; set; } = "";
        public string? PaymentStatus { get; set; } = "";
    }

}
