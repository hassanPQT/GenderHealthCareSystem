using Microsoft.AspNetCore.Mvc;

namespace PRN222_Final.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
