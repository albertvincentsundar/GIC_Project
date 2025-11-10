namespace TestClient.Components
{
    using System.ComponentModel.DataAnnotations;

    public class Product
    {
        public int ProductId { get; set; }

        [Required]
        public string ProductName { get; set; }

        [Range(0.50, double.MaxValue)]
        public decimal Price { get; set; }
    }

}
