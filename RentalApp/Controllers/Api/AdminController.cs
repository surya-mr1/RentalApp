using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentalApp.Data;

namespace RentalApp.Controllers.Api
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ Users + their properties (NO ADMIN USERS)
        [HttpGet("users-with-properties")]
        public IActionResult GetUsersWithProperties()
        {
            var data = _context.Users
                .Where(u => u.Role != "Admin") // ❗ exclude admins
                .Select(u => new
                {
                    u.Id,
                    u.Name,
                    u.Email,
                    u.Role,
                    Properties = _context.Properties
                        .Where(p => p.OwnerId == u.Id)
                        .ToList()
                })
                .ToList();

            return Ok(data);
        }

        // ✅ Delete user
        [HttpDelete("user/{id}")]
        public IActionResult DeleteUser(int id)
        {
            var user = _context.Users.Find(id);

            if (user == null)
                return NotFound();

            if (user.Role == "Admin")
                return BadRequest("Cannot delete admin");

            _context.Users.Remove(user);
            _context.SaveChanges();

            return Ok();
        }

        // ✅ Delete property
        [HttpDelete("property/{id}")]
        public IActionResult DeleteProperty(int id)
        {
            var property = _context.Properties.Find(id);

            if (property == null)
                return NotFound();

            _context.Properties.Remove(property);
            _context.SaveChanges();

            return Ok();
        }
    }
}