using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using hotelmanagementsystem.Models;
using Microsoft.AspNetCore.Authorization;

namespace hotelmanagementsystem.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var bookings = _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Room)
                .ToList();

            return View(bookings);
        }

        public IActionResult Create()
        {
            ViewBag.Rooms = _context.Rooms
                .Where(r => r.Status == "Available")
                .ToList();

            var booking = new Booking
            {
                CheckInDate = DateTime.Today,
                CheckOutDate = DateTime.Today.AddDays(1)
            };

            return View(booking);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Booking booking, Customer customer)
        {
            ViewBag.Rooms = _context.Rooms
                .Where(r => r.Status == "Available")
                .ToList();

            if (booking.CheckOutDate <= booking.CheckInDate)
            {
                ModelState.AddModelError("", "Check-out date must be after check-in date.");
                return View(booking);
            }

            var room = await _context.Rooms
                .FirstOrDefaultAsync(r => r.RoomId == booking.RoomId);

            if (room == null)
            {
                ModelState.AddModelError("", "Selected room not found.");
                return View(booking);
            }

            

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            booking.CustomerId = customer.CustomerId;

            booking.CheckInDate = DateTime.SpecifyKind(
                booking.CheckInDate,
                DateTimeKind.Utc);

            booking.CheckOutDate = DateTime.SpecifyKind(
                booking.CheckOutDate,
                DateTimeKind.Utc);

            int days = (booking.CheckOutDate - booking.CheckInDate).Days;

            booking.TotalAmount = days * room.PricePerDay;

            room.Status = "Booked";

            booking.Customer = null;
            booking.Room = null;

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}