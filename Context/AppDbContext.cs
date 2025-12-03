using Library.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.Context
{
    //DATABASE CONTEXT CLASS FOR ENTITY FRAMEWORK CORE
    public class AppDbContext:DbContext
    {
        //INITIALIZES DB CONTEXT WITH CONNECTION OPTIONS
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        {
            // IN HERE I WILL PASS THE OPTIONS TO THE BASE DBcontext CLASS
        }

        // THIS REPRESENTS/CREATES THE TABLES IN THE DATABASE
        public DbSet<Book> Book { get; set; }   
    }
}
