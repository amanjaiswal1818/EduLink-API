using EduLink.Api.Data;
using EduLink.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduLink.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public CoursesController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Course>>> GetAll()
        {
            return await _db.Courses
                .Include(c => c.Teacher)
                .ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Course>> GetById(int id)
        {
            var c = await _db.Courses
                .Include(c => c.Teacher)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (c == null) return NotFound();
            return c;
        }

        [HttpPost]
        public async Task<ActionResult<Course>> Create(Course c)
        {
            _db.Courses.Add(c);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = c.Id }, c);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Course c)
        {
            if (id != c.Id) return BadRequest();

            _db.Entry(c).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var c = await _db.Courses.FindAsync(id);
            if (c == null) return NotFound();

            _db.Courses.Remove(c);
            await _db.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/courses/5/students
        [HttpGet("{id:int}/students")]
        public async Task<ActionResult<IEnumerable<Student>>> GetStudentsInCourse(int id)
        {
            var exists = await _db.Courses.AnyAsync(c => c.Id == id);
            if (!exists) return NotFound("Course not found.");

            var students = await _db.Enrollments
                .Where(e => e.CourseId == id)
                .Include(e => e.Student)
                .Select(e => e.Student!)
                .ToListAsync();

            return students;
        }
    }
}
