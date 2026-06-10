namespace Fanex.Data.WebDemo.Controllers
{
    using Fanex.Data.Demo;
    using Fanex.Data.Demo.Enum;
    using Microsoft.AspNetCore.Mvc;
    using Newtonsoft.Json;

    public class HomeController : Controller
    {
        private readonly IObjectDbDemoService _service;

        public HomeController(IObjectDbDemoService service)
            => _service = service;

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(int orderId)
        {
            var data = JsonConvert.SerializeObject(_service.GetOrder(ParameterSetType.StronglyTypedObject, orderId), Formatting.Indented);

            ViewBag.Data = data;

            return View();
        }
    }
}