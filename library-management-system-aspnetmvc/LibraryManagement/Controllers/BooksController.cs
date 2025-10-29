using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Models;
using LibraryManagement.Services;

namespace LibraryManagement.Controllers
{
    public class BooksController : Controller
    {
        private readonly IBookService _service;
        public BooksController(IBookService service) => _service = service;

        public IActionResult Index()
        {
            var books = _service.GetAll();
            return View(books);
        }

        public IActionResult Details(int id)
        {
            var b = _service.GetById(id);
            if (b == null) return NotFound();
            return View(b);
        }

        public IActionResult Create() => View(new Book());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Book book)
        {
            if (!ModelState.IsValid) return View(book);
            _service.Create(book);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var b = _service.GetById(id);
            if (b == null) return NotFound();
            return View(b);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Book book)
        {
            if (!ModelState.IsValid) return View(book);
            if (!_service.Update(book)) return NotFound();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var b = _service.GetById(id);
            if (b == null) return NotFound();
            return View(b);
        }

        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _service.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
