using Library.Models;
using Library.Models.Entities;
using Library.Services;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace Library.Controllers
{
    public class HomeController : Controller
    {
        private readonly BookService _bookService;

        public HomeController( BookService bookService) 
        {
            _bookService = bookService;
        }

        public IActionResult Index()
        {
            Book book = new Book()
            {
                Id = Guid.NewGuid(),
                Title = "De Bello Gallico",
                Description = "Cesar's wars in Gallia",
                ISBN = "PQRR12143432087",
                PublicationYear = 2015
            };
            //INSERT INTO DB
            bool result = this._bookService.CreateBooks(book);
            //GET ALL FROM DB
            List<Book> fromDB = this._bookService.GetAllBooks();
            // GET FIRST BY ID
            Book firstFromDB = this._bookService.Get(fromDB[0].Id);
            // UPDATE-EDIT BOOK
            if (firstFromDB != null) 
            {
                firstFromDB.Description = "Cesar's wars in Gallia new edition";
                bool editResult = this._bookService.UpdateBooks(firstFromDB);
            }

            // REMOVE
            bool deleteResult = this._bookService.DeleteBooks(firstFromDB.Id);

            return View();
        }


        public IActionResult Privacy()
        {
            return View();
        }
        
    }
}
