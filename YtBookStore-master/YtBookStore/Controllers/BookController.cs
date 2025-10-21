using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using YtBookStore.Models.Domain;
using YtBookStore.Repositories.Abstract;

namespace YtBookStore.Controllers
{
    public class BookController : Controller
    {
        private readonly IBookService _bookService;
        private readonly IAuthorService _authorService;
        private readonly IGenreService _genreService;
        private readonly IPublisherService _publisherService;

        public BookController(IBookService bookService, IGenreService genreService, IPublisherService publisherService, IAuthorService authorService)
        {
            _bookService = bookService;
            _genreService = genreService;
            _publisherService = publisherService;
            _authorService = authorService;
        }

        public IActionResult Add()
        {
            var model = InitializeBookViewModel(new Book());
            return View(model);
        }

        [HttpPost]
        public IActionResult Add(Book model)
        {
            InitializeBookViewModel(model);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (_bookService.Add(model))
            {
                TempData["msg"] = "Added Successfully";
                return RedirectToAction(nameof(Add));
            }

            TempData["msg"] = "Error has occurred on server side.";
            return View(model);
        }

        public IActionResult Update(int id)
        {
            var model = _bookService.FindById(id);

            if (model == null)
            {
                return NotFound();
            }

            model = InitializeBookViewModel(model);
            return View(model);
        }

        [HttpPost]
        public IActionResult Update(Book model)
        {
            InitializeBookViewModel(model);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (_bookService.Update(model))
            {
                TempData["msg"] = "Updated Successfully";
                return RedirectToAction(nameof(GetAll));
            }

            TempData["msg"] = "Error has occurred on server side.";
            return View(model);
        }

        public IActionResult Delete(int id)
        {
            if (_bookService.Delete(id))
            {
                TempData["msg"] = "Deleted Successfully";
            }
            else
            {
                TempData["msg"] = "Error occurred on server side.";
            }

            return RedirectToAction(nameof(GetAll));
        }

        public IActionResult GetAll()
        {
            var data = _bookService.GetAll();
            return View(data);
        }

        private Book InitializeBookViewModel(Book model)
        {
            model.AuthorList = _authorService.GetAll()
                .Select(a => new SelectListItem { Text = a.AuthorName, Value = a.Id.ToString(), Selected = a.Id == model.AuthorId })
                .ToList();

            model.PublisherList = _publisherService.GetAll()
                .Select(p => new SelectListItem { Text = p.PublisherName, Value = p.Id.ToString(), Selected = p.Id == model.PubhlisherId })
                .ToList();

            model.GenreList = _genreService.GetAll()
                .Select(g => new SelectListItem { Text = g.Name, Value = g.Id.ToString(), Selected = g.Id == model.GenreId })
                .ToList();

            return model;
        }
    }
}
