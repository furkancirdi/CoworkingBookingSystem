using Coworking.APP.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Coworking.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly CoworkingDb _db;

        public BookingsController(CoworkingDb db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Booking>>> Get()
        {
            var bookings = await _db.Bookings.ToListAsync();
            return Ok(bookings);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Booking>> Get(int id)
        {
            var booking = await _db.Bookings.FindAsync(id);

            if (booking == null)
                return NotFound();

            return Ok(booking);
        }

        [HttpPost]
        public async Task<ActionResult<Booking>> Post(Booking booking)
        {
            var branchExists = await _db.Branches.AnyAsync(b => b.Id == booking.BranchId);
            if (!branchExists)
                return BadRequest("Invalid BranchId.");

            if (booking.StartDate >= booking.EndDate)
                return BadRequest("StartDate must be earlier than EndDate.");

            if (booking.RoomId == null && booking.DeskId == null)
                return BadRequest("Either RoomId or DeskId must be provided.");

            if (booking.RoomId != null && booking.DeskId != null)
                return BadRequest("Only one of RoomId or DeskId should be provided.");

            if (booking.RoomId != null)
            {
                var roomExists = await _db.Rooms.AnyAsync(r => r.Id == booking.RoomId.Value);
                if (!roomExists)
                    return BadRequest("Invalid RoomId.");
            }

            if (booking.DeskId != null)
            {
                var deskExists = await _db.Desks.AnyAsync(d => d.Id == booking.DeskId.Value);
                if (!deskExists)
                    return BadRequest("Invalid DeskId.");
            }

            if (string.IsNullOrWhiteSpace(booking.Status))
                booking.Status = "Active";

            _db.Bookings.Add(booking);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = booking.Id }, booking);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Booking booking)
        {
            if (id != booking.Id)
                return BadRequest();

            var bookingExists = await _db.Bookings.AnyAsync(b => b.Id == id);
            if (!bookingExists)
                return NotFound();

            var branchExists = await _db.Branches.AnyAsync(b => b.Id == booking.BranchId);
            if (!branchExists)
                return BadRequest("Invalid BranchId.");

            if (booking.StartDate >= booking.EndDate)
                return BadRequest("StartDate must be earlier than EndDate.");

            if (booking.RoomId == null && booking.DeskId == null)
                return BadRequest("Either RoomId or DeskId must be provided.");

            if (booking.RoomId != null && booking.DeskId != null)
                return BadRequest("Only one of RoomId or DeskId should be provided.");

            if (booking.RoomId != null)
            {
                var roomExists = await _db.Rooms.AnyAsync(r => r.Id == booking.RoomId.Value);
                if (!roomExists)
                    return BadRequest("Invalid RoomId.");
            }

            if (booking.DeskId != null)
            {
                var deskExists = await _db.Desks.AnyAsync(d => d.Id == booking.DeskId.Value);
                if (!deskExists)
                    return BadRequest("Invalid DeskId.");
            }

            _db.Entry(booking).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var booking = await _db.Bookings.FindAsync(id);

            if (booking == null)
                return NotFound();

            _db.Bookings.Remove(booking);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}