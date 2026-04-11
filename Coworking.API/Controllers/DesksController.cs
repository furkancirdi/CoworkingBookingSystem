using Coworking.APP.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Coworking.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DesksController : ControllerBase
    {
        private readonly CoworkingDb _db;

        public DesksController(CoworkingDb db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Desk>>> Get()
        {
            var desks = await _db.Desks.ToListAsync();
            return Ok(desks);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Desk>> Get(int id)
        {
            var desk = await _db.Desks.FindAsync(id);

            if (desk == null)
                return NotFound();

            return Ok(desk);
        }

        [HttpPost]
        public async Task<ActionResult<Desk>> Post(Desk desk)
        {
            var branchExists = await _db.Branches.AnyAsync(b => b.Id == desk.BranchId);
            if (!branchExists)
                return BadRequest("Invalid BranchId.");

            _db.Desks.Add(desk);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = desk.Id }, desk);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Desk desk)
        {
            if (id != desk.Id)
                return BadRequest();

            var deskExists = await _db.Desks.AnyAsync(d => d.Id == id);
            if (!deskExists)
                return NotFound();

            var branchExists = await _db.Branches.AnyAsync(b => b.Id == desk.BranchId);
            if (!branchExists)
                return BadRequest("Invalid BranchId.");

            _db.Entry(desk).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var desk = await _db.Desks.FindAsync(id);

            if (desk == null)
                return NotFound();

            _db.Desks.Remove(desk);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}