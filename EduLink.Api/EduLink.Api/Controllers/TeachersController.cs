using EduLink.Api.Data;
using EduLink.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduLink.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeachersController : ControllerBase
    {
        private readonly AppDbContext _db;
        public TeachersController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Teacher>>> GetAll()
        {
            return await _db.Teachers.ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Teacher>> GetById(int id)
        {
            var t = await _db.Teachers.FindAsync(id);
            if (t == null) return NotFound();
            return t;
        }

        [HttpPost]
        public async Task<ActionResult<Teacher>> Create(Teacher t)
        {
            _db.Teachers.Add(t);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = t.Id }, t);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Teacher t)
        {
            if (id != t.Id) return BadRequest();

            _db.Entry(t).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var t = await _db.Teachers.FindAsync(id);
            if (t == null) return NotFound();

            _db.Teachers.Remove(t);
            await _db.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/teachers/5/courses
        [HttpGet("{id:int}/courses")]
        public async Task<ActionResult<IEnumerable<Course>>> GetCoursesForTeacher(int id)
        {
            var exists = await _db.Teachers.AnyAsync(t => t.Id == id);
            if (!exists) return NotFound("Teacher not found.");

            return await _db.Courses
                .Where(c => c.TeacherId == id)
                .ToListAsync();
        }
    }
}
