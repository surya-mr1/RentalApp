using Microsoft.AspNetCore.Mvc;

namespace RentalApp.Controllers
{
    public class AuthMvcController : Controller
    {

        public IActionResult Register()
        {
            return View();
        }
        public IActionResult Login()
        {
            return View();
        }

    }
}