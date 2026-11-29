
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CartelHotelManagement.Data;
using CartelHotelManagement.Models;
using Microsoft.AspNetCore.Authorization;
namespace CartelHotelManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoomTypesController : Controller
    {
        private readonly HotelDbContext _context;

        public RoomTypesController(HotelDbContext context)
        {
            _context = context;
        }

        // GET: RoomTypes
        public async Task<IActionResult> Index()
        {
            var roomTypes = await _context.RoomTypes
                .Include(r => r.Rooms)
                .OrderBy(r => r.Id)
                .ToListAsync();

            return View(roomTypes);
        }

        // GET: RoomTypes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var roomType = await _context.RoomTypes
                .Include(r => r.Rooms)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (roomType == null)
                return NotFound();

            return View(roomType);
        }

        // GET: RoomTypes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: RoomTypes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RoomType roomType)
        {
            if (ModelState.IsValid)
            {
                _context.RoomTypes.Add(roomType);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Room type added successfully.";

                return RedirectToAction(nameof(Index));
            }

            return View(roomType);
        }

        // GET: RoomTypes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var roomType = await _context.RoomTypes.FindAsync(id);

            if (roomType == null)
                return NotFound();

            return View(roomType);
        }

        // POST: RoomTypes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RoomType roomType)
        {
            if (id != roomType.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                var existing = await _context.RoomTypes
                    .FindAsync(id);

                if (existing == null)
                    return NotFound();

                existing.Name = roomType.Name;
                existing.Description = roomType.Description;
                existing.PricePerNight = roomType.PricePerNight;
                existing.Capacity = roomType.Capacity;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Room type updated successfully.";

                return RedirectToAction(nameof(Index));
            }

            return View(roomType);
        }

        // GET: RoomTypes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var roomType = await _context.RoomTypes
                .FirstOrDefaultAsync(r => r.Id == id);

            if (roomType == null)
                return NotFound();

            return View(roomType);
        }

        // POST: RoomTypes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var roomType = await _context.RoomTypes
                .FindAsync(id);

            if (roomType == null)
                return NotFound();

            var hasRooms = await _context.Rooms
                .AnyAsync(r => r.RoomTypeId == id);

            if (hasRooms)
            {
                TempData["Error"] =
                    "Cannot delete this room type because rooms are associated with it.";

                return RedirectToAction(nameof(Index));
            }

            _context.RoomTypes.Remove(roomType);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Room type deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
