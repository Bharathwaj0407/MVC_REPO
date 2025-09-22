using codefirstapproachday2.Models;
using codefirstapproachday2.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace codefirstapproachday2.Controllers
{
    public class BooksController : Controller
    {

        private readonly BookRepository _repo;
        private readonly BookAuthorContext _bookcontext;

        public BooksController(BookRepository repo, BookAuthorContext bookcontext)
        {
            _repo = repo;
            _bookcontext = bookcontext;
        }

        public async Task<IActionResult> Index()
        {
            var books = await _repo.GetAll();
            return View(books);
        }

        public IActionResult Create()
        {
            // ✅ Pass authors for dropdown
            ViewBag.AuthorId = new SelectList(_bookcontext.Authors.ToList(), "AuthorId", "AuthName");
            return View();
        }

        // POST: Books/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book)
        {
            if (ModelState.IsValid)
            {
                await _repo.Create(book);
                return RedirectToAction(nameof(Index));
            }

            // Reload dropdown if validation fails
            ViewBag.AuthorId = new SelectList(_bookcontext.Authors.ToList(), "AuthorId", "AuthName", book.AuthorId);
            return View(book);
        }




        ////_bookcontext instance variable 
        //private readonly BookAuthorContext _bookcontext;

        //public BooksController(BookAuthorContext bookcontext)
        //{
        //    _bookcontext = bookcontext;
        //}

        //public IActionResult Index()
        //{
        //    IEnumerable<Book> books= _bookcontext.Books.ToList();
        //    return View(books);
        //}
        //public IActionResult Details(int id)
        //{
        //    Book book = _bookcontext.Books.FirstOrDefault(a => a.BookId == id) ?? throw new KeyNotFoundException("Key not found");
        //    return View(book);
        //}
        //[HttpGet]
        //public IActionResult Create()
        //{
        //    ViewBag.AuthorId=new SelectList(_bookcontext.Authors.ToList(),"AuthorId","AuthorName");
        //    return View();
        //}
        //[HttpPost]
        //public IActionResult Create(Book book)
        //{
        //    ViewBag.AuthorId = new SelectList(_bookcontext.Authors.ToList(), "AuthorId", "AuthorName");
        //    //ViewData["AuthorId"]=new SelectList(_bookcontext.Authors.ToList(), "AuthorId", "AuthorName");
        //    _bookcontext.Add(book);
        //    _bookcontext.SaveChanges();
        //    return RedirectToAction("Index");
        //}
        //[HttpGet]
        //public IActionResult Edit(int id)
        //{
        //    Book book=_bookcontext.Books.FirstOrDefault(a=>a.BookId==id)?? throw new KeyNotFoundException("Key not found");
        //    ViewBag.AuthorId = new SelectList(_bookcontext.Authors.ToList(), "AuthorId", "AuthorName");
        //    return View(book);
        //}
        //[HttpPost]
        //public IActionResult Edit(int id,Book book)
        //{
        //    Book cbook = _bookcontext.Books.FirstOrDefault(a => a.BookId == id);
        //    ViewBag.AuthorId = new SelectList(_bookcontext.Authors.ToList(), "AuthorId", "AuthorName");
        //    cbook.Title= book.Title;
        //    cbook.price = book.price;
        //    cbook.AuthorId = book.AuthorId;
        //    cbook.publicationyear = book.publicationyear;
        //    _bookcontext.SaveChanges();
        //    return RedirectToAction("Index");
        //}
        //[HttpGet]
        //public IActionResult Delete(int id)
        //{
        //    Book book=_bookcontext.Books.FirstOrDefault(b=>b.BookId==id);
        //    return View(book);
        //}
        //[HttpPost]
        //public IActionResult Delete(Book book)
        //{
        //    _bookcontext.Remove(book);
        //    _bookcontext.SaveChanges();
        //    return RedirectToAction("Index");
        //}
    }
}
