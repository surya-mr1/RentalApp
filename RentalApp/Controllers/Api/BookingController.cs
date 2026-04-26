using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentalApp.Data;
using RentalApp.Models;
using System.Security.Claims;

namespace RentalApp.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BookingController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ CREATE BOOKING (Renter)
        [Authorize(Roles = "Renter")]
        [HttpPost]
        public IActionResult Create(Booking booking)
        {
            var email = User.FindFirstValue(ClaimTypes.Name);
            var user = _context.Users.FirstOrDefault(u => u.Email == email);

            var exists = _context.Bookings
                .Any(b => b.UserId == user.Id && b.PropertyId == booking.PropertyId);

            if (exists)
                return BadRequest("Already booked");

            booking.UserId = user.Id;
            booking.Status = "Pending";

            _context.Bookings.Add(booking);
            _context.SaveChanges();

            return Ok(booking);
        }

        // ✅ UPDATE STATUS (Owner only + secure)
        [Authorize(Roles = "Owner")]
        [HttpPut("{id}")]
        public IActionResult UpdateStatus(int id, string status)
        {
            var email = User.FindFirstValue(ClaimTypes.Name);
            var user = _context.Users.FirstOrDefault(u => u.Email == email);

            var booking = _context.Bookings.Find(id);
            if (booking == null) return NotFound();

            var property = _context.Properties.Find(booking.PropertyId);

            // ❗ Ensure owner owns this property
            if (property == null || property.OwnerId != user.Id)
                return Unauthorized();

            booking.Status = status;

            _context.SaveChanges();

            return Ok(booking);
        }

        // ✅ GET BOOKINGS (Renter / Owner)
        [Authorize]
        [HttpGet]
        public IActionResult GetAll()
        {
            var email = User.FindFirstValue(ClaimTypes.Name);
            var user = _context.Users.FirstOrDefault(u => u.Email == email);

            // 🔹 RENTER → only their bookings
            if (user.Role == "Renter")
            {
                var bookings = _context.Bookings
                    .Join(_context.Properties,
                        b => b.PropertyId,
                        p => p.Id,
                        (b, p) => new { b, p })
                    .Join(_context.Users,
                        bp => bp.p.OwnerId,
                        u => u.Id,
                        (bp, u) => new
                        {
                            bp.b.Id,
                            bp.b.PropertyId,
                            PropertyTitle = bp.p.Title,
                            bp.p.Address,
                            bp.p.RentPerMonth,
                            bp.p.ImagePath,

                            OwnerName = u.Email, // 👈 CHANGE HERE if you have Name

                            bp.b.MoveInDate,
                            bp.b.DurationMonths,
                            bp.b.Status,
                            bp.b.UserId
                        })
                    .Where(x => x.UserId == user.Id)
                    .ToList();

                return Ok(bookings);
            }

            // 🔹 OWNER → only bookings of their properties
            if (user.Role == "Owner")
            {
                var bookings = _context.Bookings
                    .Join(_context.Properties,
                        b => b.PropertyId,
                        p => p.Id,
                        (b, p) => new { b, p })
                    .Where(x => x.p.OwnerId == user.Id)
                    .Select(x => x.b)
                    .ToList();

                return Ok(bookings);
            }

            // 🔹 ADMIN → all bookings
            return Ok(_context.Bookings.ToList());
        }

        // ✅ OWNER BOOKINGS (Detailed View)
        [Authorize(Roles = "Owner")]
        [HttpGet("owner")]
        public IActionResult GetOwnerBookings()
        {
            var email = User.FindFirstValue(ClaimTypes.Name);
            var user = _context.Users.FirstOrDefault(u => u.Email == email);

            var bookings = _context.Bookings
                .Join(_context.Properties,
                    b => b.PropertyId,
                    p => p.Id,
                    (b, p) => new { b, p })
                .Where(x => x.p.OwnerId == user.Id)
                .Select(x => new
                {
                    x.b.Id,
                    PropertyTitle = x.p.Title,
                    x.p.Address,
                    x.p.RentPerMonth,
                    x.p.ImagePath,
                    x.b.MoveInDate,
                    x.b.DurationMonths,
                    x.b.Status,
                    x.b.UserId
                })
                .ToList();

            return Ok(bookings);
        }
    }
}