
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CartelHotelManagement.Models;
using CartelHotelManagement.Data;

namespace CartelHotelManagement.Controllers
{
    public class HomeController : Controller
    {
        private readonly HotelDbContext _context;

        public HomeController(HotelDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Rooms()
        {
            return View();
        }

        public IActionResult Booking()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Booking(BookingViewModel model)
        {
            if (model.CheckIn.Date < DateTime.Today)
            {
                ModelState.AddModelError("CheckIn", "Check-in date cannot be in the past.");
            }

            if (model.CheckOut.Date <= model.CheckIn.Date)
            {
                ModelState.AddModelError("CheckOut", "Check-out must be after check-in.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var roomType = await _context.RoomTypes
                .FirstOrDefaultAsync(rt => rt.Name == model.RoomType);

            if (roomType == null)
            {
                ModelState.AddModelError("RoomType", "Invalid room type.");
                return View(model);
            }

            if (model.Guests > roomType.Capacity)
            {
                ModelState.AddModelError("Guests",
                    $"This room type can accommodate up to {roomType.Capacity} guests.");
                return View(model);
            }

            var room = await _context.Rooms
                .Where(r => r.RoomTypeId == roomType.Id && r.IsAvailable)
                .Where(r => !r.Bookings.Any(b =>
                    b.CheckIn < model.CheckOut &&
                    b.CheckOut > model.CheckIn &&
                    b.Status != "Cancelled"))
                .FirstOrDefaultAsync();

            if (room == null)
            {
                ModelState.AddModelError("RoomType",
                    "No room is available for the selected dates.");
                return View(model);
            }

            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.Email == model.Email);

            if (customer == null)
            {
                customer = new Customer
                {
                    FullName = model.FullName,
                    Email = model.Email,
                    Phone = model.Phone
                };

                _context.Customers.Add(customer);
                await _context.SaveChangesAsync();
            }

            var booking = new Booking
            {
                CustomerId = customer.Id,
                RoomId = room.Id,
                CheckIn = model.CheckIn,
                CheckOut = model.CheckOut,
                Guests = model.Guests,
                SpecialRequests = model.SpecialRequests,
                Status = "Pending"
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return View("BookingConfirmation", model);
        }

        public IActionResult Contact()
        {
            return View();
        }
    }
}
