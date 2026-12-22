using Microsoft.AspNetCore.Mvc;

namespace Asus.Areas.Admin.Controllers
{
    public class CategoriesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
