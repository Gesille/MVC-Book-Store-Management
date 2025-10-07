namespace BookStore.Models
{
    public class AuthorDbRepository:IRepository<Author>
    {
        BookStoreDBContext db;
        public AuthorDbRepository(BookStoreDBContext _db)
        {
            this.db = _db;
        }
        public void Add(Author author)
        {
         
            db.Authors.Add(author);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            var author = GetById(id);
            db.Authors.Remove(author);
            db.SaveChanges();
        }

        public void Edit(int id, Author newAuthor)
        {

            db.Update(newAuthor);
            db.SaveChanges();
        }

        public IList<Author> GetAll()
        {
            return db.Authors.ToList();
        }

        public Author GetById(int id)
        {

            var author=db.Authors.SingleOrDefault(a => a.Id == id);
            return author;
        }
     
    }
}
