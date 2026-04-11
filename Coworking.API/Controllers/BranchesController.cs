using Coworking.APP.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Coworking.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranchesController : ControllerBase
    {
        private readonly CoworkingDb _db;

        public BranchesController(CoworkingDb db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Branch>>> Get()
        {
            var branches = await _db.Branches.ToListAsync();
            return Ok(branches);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Branch>> Get(int id)
        {
            var branch = await _db.Branches.FindAsync(id);

            if (branch == null)
                return NotFound();

            return Ok(branch);
        }

        [HttpPost]
        public async Task<ActionResult<Branch>> Post(Branch branch)
        {
            _db.Branches.Add(branch);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = branch.Id }, branch);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Branch branch)
        {
            if (id != branch.Id)
                return BadRequest();

            var exists = await _db.Branches.AnyAsync(b => b.Id == id);
            if (!exists)
                return NotFound();

            _db.Entry(branch).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var branch = await _db.Branches.FindAsync(id);

            if (branch == null)
                return NotFound();

            _db.Branches.Remove(branch);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}