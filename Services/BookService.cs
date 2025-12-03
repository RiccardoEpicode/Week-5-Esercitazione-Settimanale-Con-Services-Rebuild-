using Library.Context;
using Library.Models.Entities;

namespace Library.Services
{
    public class BookService
    {
        private readonly AppDbContext _db;
        public BookService(AppDbContext db) 
        {  
            _db = db; 
        }

        public Book Get(Guid id)
        {
            return this._db.Book.FirstOrDefault(p=>p.Id == id);
        }
        public List<Book> GetAllBooks()
        {
            return this._db.Book.ToList();
        }
        public bool CreateBooks(Book book)
        {
            //INSERT BOOKS
            this._db.Book.Add(book);
            if (this._db.SaveChanges() > 0)
            {
                return true;
            }
            return false;
        }
        public bool UpdateBooks(Book book)
        {
            if (this._db.SaveChanges() > 0)
            {
                return true;
            }
            return false;
        }
        public bool DeleteBooks(Guid Id)
        {
            Book toDelete = this.Get(Id);
            if (toDelete != null) { 
                this._db.Book.Remove(toDelete);
                if (this._db.SaveChanges() > 0)
                {
                    return true;
                }
            }
            return false;
        }

        public bool Save() 
        {
            if (this._db.SaveChanges() > 0)
            {
                return true;
            }
            return false;
        }

    }
}
