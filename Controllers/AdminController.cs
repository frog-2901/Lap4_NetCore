using Microsoft.AspNetCore.Mvc;

namespace Lap4.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
