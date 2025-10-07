namespace BookStore.Models
{
    public interface IRepository<T>
    {
      public  IList<T> GetAll();
      public  T GetById(int id);
      public  void Add(T item);
      public void Edit(int id, T item);
      public  void Delete(int id);
    }
}
