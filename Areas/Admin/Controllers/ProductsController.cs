using Microsoft.AspNetCore.Mvc;

namespace Asus.Areas.Admin.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
