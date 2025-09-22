using codefirstapproachday2.Models;
using codefirstapproachday2.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace codefirstapproachday2.Controllers
{
    //public class AuthorController : Controller
    public class AuthorController : Controller
    {
        private readonly AuthorRepository _repo;

        public AuthorController(AuthorRepository repo)
        {
            _repo = repo;
        }


        public async Task<ActionResult> Index()
        {
            IEnumerable<Author> lstauthrs = await _repo.GetAll();
            return View(lstauthrs);
        }


        // GET: Author/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Author/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Author newAuthor)
        {

            {
                bool created = await _repo.Create(newAuthor);
                if (created)
                {
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Unable to save author. Please try again.");
            }
            return View(newAuthor);
        }


        public async Task<IActionResult> Delete(int id)
        {
            var author = await _repo.Getbyid(id);
            if (author == null)
            {
                return NotFound();
            }
            return View(author);
        }

        // POST: Author/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool deleted = await _repo.Delete(id);
            if (deleted)
            {
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Unable to delete author. Please try again.");
            return RedirectToAction(nameof(Index));
        }

        //private readonly BookAuthorContext _authorContext;
        //public AuthorController(BookAuthorContext authorContext)
        //{
        //    _authorContext = authorContext;
        //}
        //public IActionResult Index(int id)
        //{
        //    IEnumerable<Author> authr = _authorContext.Authors.ToList();
        //    return View(authr);
        //}
        //public IActionResult Details(int id = 11)
        //{
        //    Author lsathurs = _authorContext.Authors.FirstOrDefault(a => a.AuthorId == id) ?? throw new KeyNotFoundException("Key Not Found");
        //    return View(lsathurs);
        //}
        //[HttpGet]
        //public IActionResult Edit(int id)
        //{
        //    Author lsathurs = _authorContext.Authors.FirstOrDefault(a => a.AuthorId == id) ?? throw new KeyNotFoundException("Key Not Found");
        //    return View(lsathurs);
        //}
        //[HttpPost]
        //public IActionResult Edit(int id, Author authr)
        //{
        //    Author currauth = _authorContext.Authors.FirstOrDefault(a => a.AuthorId == id);
        //    currauth.AuthorName = authr.AuthorName;
        //    _authorContext.SaveChanges();
        //    return RedirectToAction("Index");
        //}

        //[HttpGet]
        //public IActionResult Create()
        //{
        //    return View();
        //}
        //[HttpPost]
        //public IActionResult Create(Author newauth)
        //{
        //    _authorContext.Add(newauth);
        //    _authorContext.SaveChanges();
        //    return RedirectToAction("Index");
        //}
        //[HttpGet]
        //public IActionResult Delete(int id)
        //{
        //    Author auth = _authorContext.Authors.FirstOrDefault(a => a.AuthorId == id);
        //    return View(auth);
        //}
        //[HttpPost]
        //public IActionResult Delete(Author auth)
        //{
        //    _authorContext.Remove(auth);
        //    _authorContext.SaveChanges();
        //    return RedirectToAction("Index");
        //}
    }
}
