using Microsoft.AspNetCore.Mvc;

namespace Asus.Areas.Admin.Controllers
{
    public class UsersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
