using Microsoft.AspNetCore.Mvc;

namespace Asus.Areas.Sales.Controllers
{
    public class OrdersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
