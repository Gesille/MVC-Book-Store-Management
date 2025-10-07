using BookStore.Models;
using BookStore.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Controllers
{
    public class BookController : Controller
    {
        private readonly IRepository<Author> AuthorRepository;

        private readonly IRepository<Book> BookRepository;
      
        public BookController(IRepository<Book> bookRepository,

        IRepository<Author> authorRepository)
        {
            this.BookRepository = bookRepository;
            this.AuthorRepository = authorRepository;
         
           
        }

        public ActionResult Index()
        {
            var booklist = BookRepository.GetAll();
            //var booklist = _bookRepository.List();
            if (booklist.Count == 0 || booklist == null)
            {
                return Content("No data found!");
            }
            return View(booklist);
        }

        public ActionResult Details(int id)
        {
            var book = BookRepository.GetById(id);
           
            return View(book);
        }
        public ActionResult Create()
        {
            return View(GetAllAuthors());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BookAuthorViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (viewModel.AuthorId == -1)
                    {
                        ViewBag.Message = "Please Select Author  from List";

                        return View(GetAllAuthors());
                    }

                    var author = AuthorRepository.GetById(viewModel.AuthorId);
                    Book book = new Book
                    {
                        Title = viewModel.Title,
                        LongDescription = viewModel.LongDescription,
                        ShortDescription = viewModel.ShortDescription,
                        Author = author

                        //Author = new Author
                        //{
                        //    Id = viewModel.AuthorId,
                        //    FullName = AuthorRepository.GetById(viewModel.AuthorId).FullName
                        //}
                    };

                    BookRepository.Add(book);

                    return RedirectToAction(nameof(Index));

                }
                catch
                {
                    return View();
                }
            }
            else
            {

                ModelState.AddModelError("", "You have  to Fill all the Required Fields");
                return View(GetAllAuthors());
            }
            
        }
        [HttpGet]
      
        public ActionResult Edit(int id)
        
        {
            Book book = BookRepository.GetById(id);
            var authorId = book.Author == null ? 0 : book.Author.Id;
           
            var viewModel = new BookAuthorViewModel
            {
                BookId = book.Id,
                Title = book.Title,
                LongDescription = book.LongDescription,
                ShortDescription = book.ShortDescription,
                //AuthorId = book.Author.Id,
                AuthorId = authorId,
                Authors = AuthorRepository.GetAll().ToList()
            };

            return View(viewModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, BookAuthorViewModel viewModel)
        {
            try
            {
                var author= AuthorRepository.GetById(viewModel.AuthorId);
     
                Book editedBook = new Book
                {
                    Id= viewModel.BookId,
                    Title = viewModel.Title,
                    LongDescription = viewModel.LongDescription,
                    ShortDescription = viewModel.ShortDescription,
                    Author=author 
                    
                   // Author = new Author
                   // {
                   //   Id = viewModel.AuthorId,
                   //   FullName = AuthorRepository.GetById(id).FullName
                   // }
                };
                BookRepository.Edit(viewModel.BookId, editedBook);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
        [HttpGet]
       
        public ActionResult Delete(int id)
        {
            var book = BookRepository.GetById(id);

            //BookAuthorViewModel viewModel = new BookAuthorViewModel
            //{
            //    BookId = book.Id,
            //    Title = book.Title,
            //    AuthorId = book.Author.Id,
 
            //};

            return View(book);
        }


        [HttpPost]
       
        public ActionResult Delete(int id, BookAuthorViewModel Book)
        {
            try
            {
    
                BookRepository.Delete(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        [HttpPost]
        List<Author> FillSelectList()
        {
            var authors= AuthorRepository.GetAll().ToList();
            authors.Insert(0, new Author { Id = -1, FullName = "---Please Select a Author" });
            return authors;
        }

        BookAuthorViewModel GetAllAuthors()
        {
            var vModel = new BookAuthorViewModel
            {

                Authors = FillSelectList() // or AuthorRepository.GetAll().ToList()
            };
            return vModel;

        }
    }
}
