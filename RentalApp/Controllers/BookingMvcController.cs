using Microsoft.AspNetCore.Mvc;

public class BookingMvcController : Controller
{
    public IActionResult MyBookings()
    {
        return View();
    }
}