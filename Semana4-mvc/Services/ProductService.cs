using Semana4_mvc.Data;
using Semana4_mvc.Models;

namespace Semana4_mvc.Services
{
    public class ProductService : IProductService
    {
        private static List<Product> products = new List<Product>();

        private readonly Data.MyDbContext _context;

        public ProductService(Data.MyDbContext context)
        {
            _context = context; 
        }

        public void AddProduct(Product product)
        {
            int id = 0;

            try
            {
                id = products.Max(p => p.Id) + 1;
            }
            catch
            {
                id = 1;
            }

            product.Id = id;
            products.Add(product);            
        }

        public void DeleteProduct(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product != null)
            {
                products.Remove(product);
            }
        }

        public Product GetById(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);            

            return product;

        }

        public List<Product> getProducts()
        {
            return _context.Products.ToList();
        }

        public void UpdateProduct(Product product)
        {
            var prod = products.FirstOrDefault(p => p.Id == product.Id);

            if (prod != null)
            {
                prod.Name = product.Name;
                prod.Price = product.Price;
                prod.Stock = product.Stock;
            }
            
        }
    }
}
