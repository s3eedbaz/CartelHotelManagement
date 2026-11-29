using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CartelHotelManagement.Data;
using CartelHotelManagement.Models;
using Microsoft.AspNetCore.Authorization;
namespace CartelHotelManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoomsController : Controller
    {
        private readonly HotelDbContext _context;

        public RoomsController(HotelDbContext context)
        {
            _context = context;
        }

        // GET: Rooms
        public async Task<IActionResult> Index()
        {
            var rooms = await _context.Rooms
                .Include(r => r.RoomType)
                .OrderBy(r => r.RoomNumber)
                .ToListAsync();

            return View(rooms);
        }

        // GET: Rooms/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var room = await _context.Rooms
                .Include(r => r.RoomType)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (room == null)
                return NotFound();

            return View(room);
        }

        // GET: Rooms/Create
        public async Task<IActionResult> Create()
        {
            await LoadRoomTypes();
            return View();
        }

        // POST: Rooms/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("RoomNumber,RoomTypeId,Description,IsAvailable")] Room room)
        {
            ModelState.Remove(nameof(Room.RoomType));

            if (ModelState.IsValid)
            {
                bool numberExists = await _context.Rooms
                    .AnyAsync(r => r.RoomNumber == room.RoomNumber);

                if (numberExists)
                {
                    ModelState.AddModelError(
                        nameof(Room.RoomNumber),
                        "This room number already exists.");
                }
                else
                {
                    _context.Rooms.Add(room);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Room added successfully.";

                    return RedirectToAction(nameof(Index));
                }
            }

            await LoadRoomTypes(room.RoomTypeId);
            return View(room);
        }

        // GET: Rooms/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
                return NotFound();

            await LoadRoomTypes(room.RoomTypeId);
            return View(room);
        }

        // POST: Rooms/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,RoomNumber,RoomTypeId,Description,IsAvailable")] Room room)
        {
            if (id != room.Id)
                return NotFound();

            ModelState.Remove(nameof(Room.RoomType));

            if (ModelState.IsValid)
            {
                bool numberExists = await _context.Rooms
                    .AnyAsync(r => r.RoomNumber == room.RoomNumber
                                && r.Id != room.Id);

                if (numberExists)
                {
                    ModelState.AddModelError(
                        nameof(Room.RoomNumber),
                        "This room number already exists.");
                }
                else
                {
                    var existingRoom = await _context.Rooms.FindAsync(id);

                    if (existingRoom == null)
                        return NotFound();

                    existingRoom.RoomNumber = room.RoomNumber;
                    existingRoom.RoomTypeId = room.RoomTypeId;
                    existingRoom.Description = room.Description;
                    existingRoom.IsAvailable = room.IsAvailable;

                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Room updated successfully.";

                    return RedirectToAction(nameof(Index));
                }
            }

            await LoadRoomTypes(room.RoomTypeId);
            return View(room);
        }

        // GET: Rooms/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var room = await _context.Rooms
                .Include(r => r.RoomType)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (room == null)
                return NotFound();

            return View(room);
        }

        // POST: Rooms/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
                return NotFound();

            bool hasBookings = await _context.Bookings
                .AnyAsync(b => b.RoomId == id);

            if (hasBookings)
            {
                TempData["Error"] =
                    "Cannot delete this room because it has associated bookings.";

                return RedirectToAction(nameof(Index));
            }

            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Room deleted successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Load room types for dropdown
        private async Task LoadRoomTypes(int? selectedId = null)
        {
            var roomTypes = await _context.RoomTypes
                .OrderBy(r => r.Name)
                .ToListAsync();

            ViewBag.RoomTypeId = new SelectList(
                roomTypes,
                "Id",
                "Name",
                selectedId);
        }
    }
}