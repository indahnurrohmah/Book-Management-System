using Microsoft.AspNetCore.Mvc;
using YtBookStore.Models.Domain.Nuget;
using YtBookStore.Repositories.Abstract;

namespace YtBookStore.Controllers
{
    public class GenreController : Controller
    {
        private readonly IGenreService _service;

        public GenreController(IGenreService service)
        {
            _service = service;
        }

        public IActionResult Add() => View();

        [HttpPost]
        public IActionResult Add(Genre model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (HandleServiceCall(() => _service.Add(model), "Added Successfully"))
            {
                return RedirectToAction(nameof(Add));
            }

            return View(model);
        }

        public IActionResult Update(int id)
        {
            var record = _service.FindById(id);

            if (record == null)
            {
                TempData["msg"] = "Record not found.";
                return RedirectToAction(nameof(GetAll));
            }

            return View(record);
        }

        [HttpPost]
        public IActionResult Update(Genre model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (HandleServiceCall(() => _service.Update(model), "Updated Successfully"))
            {
                return RedirectToAction(nameof(GetAll));
            }

            return View(model);
        }

        public IActionResult Delete(int id)
        {
            HandleServiceCall(() => _service.Delete(id), "Deleted Successfully");
            return RedirectToAction(nameof(GetAll));
        }

        public IActionResult GetAll()
        {
            var data = _service.GetAll();
            return View(data);
        }

        private bool HandleServiceCall(Func<bool> serviceAction, string successMessage)
        {
            try
            {
                if (serviceAction())
                {
                    TempData["msg"] = successMessage;
                    return true;
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "An error occurred: " + ex.Message;
            }

            TempData["msg"] = "Error occurred on server side.";
            return false;
        }
    }
}
