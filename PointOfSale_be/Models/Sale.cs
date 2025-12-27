namespace PointOfSale_be.Models
{
    public class Sale
    {
        public int Id { get; set; }
        public int IdPaymetMethod { get; set; }
        public PaymentMethod? PaymentMethod { get; set; }
        public string DateSale { get; set; } = "";
        public double Total { get; set; }
    }
}
