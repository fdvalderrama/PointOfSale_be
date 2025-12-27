namespace PointOfSale_be.Models
{
    public class Product
    {
        public int Id { get; set; }
        public int IdCategory { get; set; }
        public Category? Category { get; set; }
        public int IdBrand { get; set; }
        public Brand? Brand { get; set; }
        public int IdFit { get; set; }
        public string Gender { get; set; } = "";
        public bool Status { get; set; }
    }
}
