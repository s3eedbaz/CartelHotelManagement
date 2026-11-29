
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CartelHotelManagement.Data;
using CartelHotelManagement.Models;

namespace CartelHotelManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class BookingsController : Controller
    {
        private readonly HotelDbContext _context;

        public BookingsController(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var bookings = await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Room)
                .ThenInclude(r => r!.RoomType)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            return View(bookings);
        }

        private async Task LoadLists()
        {
            ViewBag.Customers = new SelectList(
                await _context.Customers.ToListAsync(),
                "Id", "FullName");

            ViewBag.Rooms = new SelectList(
                await _context.Rooms.Include(r => r.RoomType)
                    .Select(r => new
                    {
                        r.Id,
                        RoomNumber = r.RoomNumber + " - " + r.RoomType!.Name
                    }).ToListAsync(),
                "Id", "RoomNumber");
        }

        private async Task<bool> IsRoomBooked(
            int roomId, DateTime checkIn, DateTime checkOut, int? bookingId = null)
        {
            return await _context.Bookings.AnyAsync(b =>
                b.RoomId == roomId &&
                b.Status != "Cancelled" &&
                b.Id != bookingId &&
                checkIn < b.CheckOut &&
                checkOut > b.CheckIn);
        }

        public async Task<IActionResult> Create()
        {
            await LoadLists();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Booking booking)
        {
            if (booking.CheckOut <= booking.CheckIn)
                ModelState.AddModelError(nameof(booking.CheckOut),
                    "Check-out must be after check-in.");

            if (await IsRoomBooked(booking.RoomId, booking.CheckIn, booking.CheckOut))
                ModelState.AddModelError(nameof(booking.RoomId),
                    "This room is already booked during these dates.");

            if (ModelState.IsValid)
            {
                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await LoadLists();
            return View(booking);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();

            await LoadLists();
            return View(booking);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Booking booking)
        {
            if (id != booking.Id) return NotFound();

            if (booking.CheckOut <= booking.CheckIn)
                ModelState.AddModelError(nameof(booking.CheckOut),
                    "Check-out must be after check-in.");

            if (await IsRoomBooked(
                booking.RoomId, booking.CheckIn, booking.CheckOut, booking.Id))
                ModelState.AddModelError(nameof(booking.RoomId),
                    "This room is already booked during these dates.");

            if (ModelState.IsValid)
            {
                _context.Update(booking);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await LoadLists();
            return View(booking);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Room)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null) return NotFound();

            return View(booking);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
