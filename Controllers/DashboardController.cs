using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CartelHotelManagement.Data;

namespace CartelHotelManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly HotelDbContext _context;

        public DashboardController(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.RoomsCount = await _context.Rooms.CountAsync();
            ViewBag.RoomTypesCount = await _context.RoomTypes.CountAsync();
            ViewBag.CustomersCount = await _context.Customers.CountAsync();
            ViewBag.BookingsCount = await _context.Bookings.CountAsync();

            return View();
        }
    }
}