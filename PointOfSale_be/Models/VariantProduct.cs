namespace PointOfSale_be.Models
{
    public class VariantProduct
    {
        public int Id { get; set; }
        public int IdProduct { get; set; }
        public Product? Product { get; set; }
        public int IdColor { get; set; }
        public Color?Color { get; set; }
        public string Size { get; set; } = "";
        public double Price { get; set; }
    }
}
