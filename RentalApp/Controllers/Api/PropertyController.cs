using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentalApp.Data;
using RentalApp.Models;
using System.Security.Claims;

namespace RentalApp.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class PropertyController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PropertyController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ GET ALL (for renters)
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Properties.ToList());
        }

        // ✅ ADD PROPERTY (Owner only)
        [Authorize(Roles = "Owner")]
        [HttpPost]
        public IActionResult Add(Property property)
        {
            // get logged-in user email
            var email = User.FindFirstValue(ClaimTypes.Name);
            var user = _context.Users.FirstOrDefault(u => u.Email == email);

            property.OwnerId = user.Id;

            _context.Properties.Add(property);
            _context.SaveChanges();

            return Ok(property);
        }

        // ✅ UPDATE
        [Authorize(Roles = "Owner")]
        [HttpPut("{id}")]
        public IActionResult Update(int id, Property updated)
        {
            var email = User.FindFirstValue(ClaimTypes.Name);
            var user = _context.Users.FirstOrDefault(u => u.Email == email);

            var property = _context.Properties.Find(id);

            if (property == null) return NotFound();
            if (property.OwnerId != user.Id) return Unauthorized();

            property.Title = updated.Title;
            property.Description = updated.Description;
            property.Address = updated.Address;
            property.RentPerMonth = updated.RentPerMonth;
            property.PropertyType = updated.PropertyType;
            property.Bedrooms = updated.Bedrooms;
            property.Bathrooms = updated.Bathrooms;
            property.Amenities = updated.Amenities;
            property.AvailableFrom = updated.AvailableFrom;
            property.AvailableTo = updated.AvailableTo;

            _context.SaveChanges();

            return Ok(property);
        }

        // ✅ DELETE
        [Authorize(Roles = "Owner")]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var property = _context.Properties.Find(id);
            if (property == null) return NotFound();

            _context.Properties.Remove(property);
            _context.SaveChanges();

            return Ok();
        }

        [HttpGet("search")]
        public IActionResult Search(
    string? location,
    decimal? minPrice,
    decimal? maxPrice,
    string? propertyType,
    int? bedrooms,
    int? bathrooms)
        {
            var query = _context.Properties.AsQueryable();

            if (!string.IsNullOrEmpty(location))
                query = query.Where(p => p.Address.Contains(location));

            if (minPrice.HasValue)
                query = query.Where(p => p.RentPerMonth >= minPrice);

            if (maxPrice.HasValue)
                query = query.Where(p => p.RentPerMonth <= maxPrice);

            if (!string.IsNullOrEmpty(propertyType))
                query = query.Where(p => p.PropertyType == propertyType);

            if (bedrooms.HasValue)
                query = query.Where(p => p.Bedrooms == bedrooms);

            if (bathrooms.HasValue)
                query = query.Where(p => p.Bathrooms == bathrooms);

            return Ok(query.ToList());
        }

        [Authorize(Roles = "Owner")]
        [HttpGet("my")]
        public IActionResult GetMyProperties()
        {
            var email = User.FindFirstValue(ClaimTypes.Name);
            var user = _context.Users.FirstOrDefault(u => u.Email == email);

            var properties = _context.Properties
                .Where(p => p.OwnerId == user.Id)
                .ToList();

            return Ok(properties);
        }

        [Authorize(Roles = "Owner")]
        [HttpPost("upload")]
        public async Task<IActionResult> AddWithImage([FromForm] Property property, IFormFile image)
        {
            var email = User.FindFirstValue(ClaimTypes.Name);
            var user = _context.Users.FirstOrDefault(u => u.Email == email);

            if (image != null)
            {
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");

                // create folder if not exists
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
                var filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }

                property.ImagePath = "/images/" + fileName;
            }

            property.OwnerId = user.Id;

            _context.Properties.Add(property);
            _context.SaveChanges();

            return Ok(property);
        }


        
        [Authorize(Roles = "Owner")]
        [HttpPut("booking/{id}")]
        public IActionResult UpdateStatus(int id, string status)
        {
            var email = User.FindFirstValue(ClaimTypes.Name);
            var user = _context.Users.FirstOrDefault(u => u.Email == email);

            var booking = _context.Bookings.Find(id);
            if (booking == null) return NotFound();

            var property = _context.Properties.Find(booking.PropertyId);

            if (property.OwnerId != user.Id)
                return Unauthorized();

            booking.Status = status;

            _context.SaveChanges();

            return Ok(booking);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var property = _context.Properties.Find(id);
            if (property == null) return NotFound();

            return Ok(property);
        }
    }
}