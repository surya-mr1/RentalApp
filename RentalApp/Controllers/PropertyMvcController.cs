using Microsoft.AspNetCore.Mvc;

namespace RentalApp.Controllers
{
    public class PropertyMvcController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult MyProperties()
        {
            return View();
        }

        public IActionResult Create()
        {
            return View();
        }

        public IActionResult Edit(int id)
        {
            return View();
        }


        public IActionResult Bookings()
        {
            return View();
        }

        public IActionResult AdminDashboard()
        {
            return View();
        }
    }
}