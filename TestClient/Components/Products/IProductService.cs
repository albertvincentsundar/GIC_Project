using UserService.Domain;

namespace TestClient.Components.Products
{
    public interface IProductService
    {
        IEnumerable<Product> GetAllProducts();        
        void CreateNewProduct(Product product);
    }
}
