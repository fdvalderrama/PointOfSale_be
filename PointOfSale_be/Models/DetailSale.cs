namespace PointOfSale_be.Models
{
    public class DetailSale
    {
        public int Id { get; set; }
        public int IdSale { get; set; }
        public Sale? Sale { get; set; }
        public int IdProduct { get; set; }
        public Product? Product { get; set; }
        public int Quantity { get; set; }
        public double UnitPrice { get; set; }
        public double Subtotal { get; set; }
    }
}
