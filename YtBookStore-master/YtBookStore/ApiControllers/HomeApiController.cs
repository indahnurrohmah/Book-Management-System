using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using YtBookStore.Models;

namespace YtBookStore.ApiControllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HomeApiController : ControllerBase
    {
        private readonly ILogger<HomeApiController> _logger;

        public HomeApiController(ILogger<HomeApiController> logger) => _logger = logger;

        [HttpGet("index")]
        public IActionResult Index()
        {
            _logger.LogInformation("Index endpoint accessed.");
            return Ok("Welcome to the Home API.");
        }

        [HttpGet("privacy")]
        public IActionResult Privacy()
        {
            _logger.LogInformation("Privacy endpoint accessed.");
            return Ok("Privacy policy information.");
        }

        [HttpGet("error")]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            var errorModel = new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            };

            _logger.LogError("Error occurred with Request ID: {RequestId}", errorModel.RequestId);

            return StatusCode(500, new { message = "An error occurred.", requestId = errorModel.RequestId });
        }
    }
}
