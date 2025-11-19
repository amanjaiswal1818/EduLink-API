using EduLink.Api.Data;
using EduLink.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduLink.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnrollmentsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public EnrollmentsController(AppDbContext db) => _db = db;

        // POST: api/enrollments/enroll?studentId=1&courseId=2
        [HttpPost("enroll")]
        public async Task<IActionResult> Enroll(int studentId, int courseId)
        {
            // Check if enrollment already exists
            var exists = await _db.Enrollments.FindAsync(studentId, courseId);
            if (exists != null)
                return Conflict("This student is already enrolled in this course.");

            // Check if student exists
            if (!await _db.Students.AnyAsync(s => s.Id == studentId))
                return NotFound("Student not found.");

            // Check if course exists
            if (!await _db.Courses.AnyAsync(c => c.Id == courseId))
                return NotFound("Course not found.");

            // Create new enrollment
            var enrollment = new Enrollment
            {
                StudentId = studentId,
                CourseId = courseId,
                EnrolledOn = DateTime.UtcNow
            };

            _db.Enrollments.Add(enrollment);
            await _db.SaveChangesAsync();

            return Ok("Student enrolled successfully.");
        }

        // DELETE: api/enrollments/unenroll?studentId=1&courseId=2
        [HttpDelete("unenroll")]
        public async Task<IActionResult> Unenroll(int studentId, int courseId)
        {
            var enrollment = await _db.Enrollments.FindAsync(studentId, courseId);
            if (enrollment == null)
                return NotFound("Enrollment not found.");

            _db.Enrollments.Remove(enrollment);
            await _db.SaveChangesAsync();

            return Ok("Student unenrolled successfully.");
        }

        // GET: api/enrollments/student/1/courses
        [HttpGet("student/{studentId:int}/courses")]
        public async Task<ActionResult<IEnumerable<Course>>> GetCoursesForStudent(int studentId)
        {
            var exists = await _db.Students.AnyAsync(s => s.Id == studentId);
            if (!exists) return NotFound("Student not found.");

            var courses = await _db.Enrollments
                .Where(e => e.StudentId == studentId)
                .Include(e => e.Course)
                .Select(e => e.Course!)
                .ToListAsync();

            return courses;
        }

        // GET: api/enrollments/course/2/students
        [HttpGet("course/{courseId:int}/students")]
        public async Task<ActionResult<IEnumerable<Student>>> GetStudentsForCourse(int courseId)
        {
            var exists = await _db.Courses.AnyAsync(c => c.Id == courseId);
            if (!exists) return NotFound("Course not found.");

            var students = await _db.Enrollments
                .Where(e => e.CourseId == courseId)
                .Include(e => e.Student)
                .Select(e => e.Student!)
                .ToListAsync();

            return students;
        }
    }
}
