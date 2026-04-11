using Coworking.APP.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Coworking.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomsController : ControllerBase
    {
        private readonly CoworkingDb _db;

        public RoomsController(CoworkingDb db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Room>>> Get()
        {
            var rooms = await _db.Rooms.ToListAsync();
            return Ok(rooms);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Room>> Get(int id)
        {
            var room = await _db.Rooms.FindAsync(id);

            if (room == null)
                return NotFound();

            return Ok(room);
        }

        [HttpPost]
        public async Task<ActionResult<Room>> Post(Room room)
        {
            var branchExists = await _db.Branches.AnyAsync(b => b.Id == room.BranchId);
            if (!branchExists)
                return BadRequest("Invalid BranchId.");

            _db.Rooms.Add(room);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = room.Id }, room);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Room room)
        {
            if (id != room.Id)
                return BadRequest();

            var roomExists = await _db.Rooms.AnyAsync(r => r.Id == id);
            if (!roomExists)
                return NotFound();

            var branchExists = await _db.Branches.AnyAsync(b => b.Id == room.BranchId);
            if (!branchExists)
                return BadRequest("Invalid BranchId.");

            _db.Entry(room).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var room = await _db.Rooms.FindAsync(id);

            if (room == null)
                return NotFound();

            _db.Rooms.Remove(room);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}