using Semana4_mvc.Models;

namespace Semana4_mvc.Services
{
    public interface IProductService
    {
        List<Product> getProducts();
        Product GetById(int id);
        void AddProduct(Product product);
        void UpdateProduct(Product product);
        void DeleteProduct(int id);
    }
}
