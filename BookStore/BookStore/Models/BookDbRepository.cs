using Microsoft.EntityFrameworkCore;

namespace BookStore.Models
{
    public class BookDbRepository:IRepository<Book>
    {
       
        BookStoreDBContext db;
        public BookDbRepository(BookStoreDBContext _db)
        {
           this.db = _db;
        }
        public void Add(Book book)
        {
           
            db.Books.Add(book);
            db.SaveChanges();
         }

        public void Delete(int id)
        {

            var book = GetById(id);
            db.Books.Remove(book);
            db.SaveChanges();
        }

        public void Edit(int id, Book editedBook)
        {
            db.Update(editedBook);
            db.SaveChanges();
        }

        public IList<Book> GetAll()
        {
            return db.Books.Include(a=>a.Author).ToList();
        }

        public Book GetById(int id)
        {
            var book = db.Books.SingleOrDefault(b => b.Id == id);
            return book;
        }
    }
}

