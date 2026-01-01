using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class UserController1 : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
