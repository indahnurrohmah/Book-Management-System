using Microsoft.AspNetCore.Mvc;
using YtBookStore.Repositories.Abstract;
using YtBookStore.Models.Domain.Nuget;

namespace YtBookStore.Controllers
{
    public class PublisherController : Controller
    {
        private readonly IPublisherService _service;

        public PublisherController(IPublisherService service) => _service = service;

        public IActionResult Add() => View();

        [HttpPost]
        public IActionResult Add(Publisher model)
        {
            if (!ModelState.IsValid) return View(model);

            return HandleServiceCall(
                () => _service.Add(model),
                nameof(Add),
                "Added Successfully",
                model
            );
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
        public IActionResult Update(Publisher model)
        {
            if (!ModelState.IsValid) return View(model);

            return HandleServiceCall(
                () => _service.Update(model),
                nameof(GetAll),
                "Updated Successfully",
                model
            );
        }

        public IActionResult Delete(int id)
        {
            var result = _service.Delete(id);
            TempData["msg"] = result ? "Deleted Successfully" : "Error occurred on server side.";
            return RedirectToAction(nameof(GetAll));
        }

        public IActionResult GetAll()
        {
            var data = _service.GetAll();
            return View(data);
        }

        private IActionResult HandleServiceCall(
            Func<bool> serviceCall,
            string redirectAction,
            string successMessage,
            Publisher model = null)
        {
            try
            {
                if (serviceCall())
                {
                    TempData["msg"] = successMessage;
                    return RedirectToAction(redirectAction);
                }

                TempData["msg"] = "Error occurred on server side.";
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["msg"] = "An unexpected error occurred.";
                Console.WriteLine(ex);
                return View(model);
            }
        }
    }
}
