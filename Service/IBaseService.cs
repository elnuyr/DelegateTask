using Delegate.Service;



namespace Delegate.Service
{
    public interface IBaseService<T>
    {
        void Add(T item);
        List<T> GetAll();
        T GetById (int id);
        void Delete (int  id);
        T Search (string item);


    }
}
