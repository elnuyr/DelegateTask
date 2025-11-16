using Delegate.Exception;
using Delegate.Helper;
using Delegate.Models;
using static Delegate.Helper.Delegate;


namespace Delegate.Service
{
    public class ProductService : IBaseService<Product>
    {
        List<Product> _products = new List<Product>();

        public void Add(Product item)
        {
            _products.Add(item);
        }

        public void Delete(int id)
        {
            var product = GetById(id);
            _products.Remove(product);
        }

        public List<Product> GetAll()
        {
            return _products;
        }

        public Product GetById(int id)
        {
            PredicateDelegate<Product> predicate = x => x.Id == id;
            var result = _products.FirstOrDefault(x => predicate(x));
            if (result == null) throw new NotFoundException("Product not exist");
            return result;
        }

        public Product Search(string item)
        {
            PredicateDelegate<Product> predicate = x => x.Color == item;
            var result = _products.FirstOrDefault(x => predicate(x));
            if (result == null) throw new NotFoundException("Product not exist");
            return result;

        }
    }
}
