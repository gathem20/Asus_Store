using Microsoft.AspNetCore.Mvc;

namespace Asus.Areas.Admin.Controllers
{
    public class OrdersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
