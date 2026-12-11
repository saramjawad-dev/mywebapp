using Microsoft.AspNetCore.Mvc;

namespace mywebapp.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
    }
}
