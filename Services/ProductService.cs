using MyApi.Models;

namespace MyApi.Services
{
    public class ProductService
    {
        private List<Product> products = new List<Product>()
        {
            new Product { Id = 1, Name = "Book", Price = 10 },
            new Product { Id = 2, Name = "Pen", Price = 2 }
        };

        public List<Product> GetAll() => products;

        public Product GetById(int id) => products.FirstOrDefault(p => p.Id == id);

        public Product Create(Product newProduct)
        {
            products.Add(newProduct);
            return newProduct;
        }

        public Product Update(int id, Product updatedProduct)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) return null;

            product.Name = updatedProduct.Name;
            product.Price = updatedProduct.Price;

            return product;
        }

        public bool Delete(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) return false;

            products.Remove(product);
            return true;
        }
    }
}