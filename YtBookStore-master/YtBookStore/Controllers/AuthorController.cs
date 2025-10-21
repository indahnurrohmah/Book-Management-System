using Microsoft.AspNetCore.Mvc;
using YtBookStore.Models.Domain.Nuget;
using YtBookStore.Repositories.Abstract;
using Microsoft.Extensions.Logging;

namespace YtBookStore.Controllers
{
    public class AuthorController : Controller
    {
        private readonly IAuthorService _service;
        private readonly ILogger<AuthorController> _logger;

        public AuthorController(IAuthorService service, ILogger<AuthorController> logger)
        {
            _service = service;
            _logger = logger;
        }

        public IActionResult Add() => View();

        [HttpPost]
        public IActionResult Add(Author model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (HandleServiceCall(() => _service.Add(model), "Added Successfully"))
                return RedirectToAction(nameof(Add));

            return View(model);
        }

        public IActionResult Update(int id)
        {
            var record = _service.FindById(id);
            return record != null ? View(record) : NotFound();
        }

        [HttpPost]
        public IActionResult Update(Author model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (HandleServiceCall(() => _service.Update(model), "Updated Successfully"))
                return RedirectToAction(nameof(GetAll));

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
                _logger.LogError(ex, "An error occurred while executing a service action.");
            }

            TempData["msg"] = "Error occurred on server side.";
            return false;
        }
    }
}
