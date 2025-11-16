using Delegate.Exception;
using Delegate.Helper;
using Delegate.Models;
using static Delegate.Helper.Delegate;


namespace Delegate.Service
{
    public class CategoryService : IBaseService<Category>
    {
        List<Category> _categories = new List<Category>();

        public void Add(Category item)
        {
            _categories.Add(item);
        }

        public void Delete(int id)
        {
            var category = GetById(id);
            _categories.Remove(category);
        }

        public List<Category> GetAll()
        {
            return _categories;
        }

        public Category GetById(int id)
        {
            PredicateDelegate<Category> predicate = c => c.Id == id;
            var result = _categories.FirstOrDefault(c  => predicate(c));
            if (result != null) throw new NotFoundException("Category not exist");
            return result;
        }

        public Category Search(string item)
        {
            PredicateDelegate<Category> predicate = x => x.Name == item;
            var result = _categories.FirstOrDefault(c => predicate(c));
            if (result != null) throw new NotFoundException("Category not exist");
            return result;
        }
    }
}
