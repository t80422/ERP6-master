using Microsoft.AspNetCore.Mvc;

namespace ERP6.Controllers
{
    public class ProcessingController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Type = "Index";
            return View();
        }

        public IActionResult Add()
        {
            ViewBag.Type = "Add";
            return View();
        }

        public IActionResult Source()
        {
            return PartialView();
        }
    }
}
