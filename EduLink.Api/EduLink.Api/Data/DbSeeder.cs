using EduLink.Api.Models;

namespace EduLink.Api.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext db)
        {
            if (db.Teachers.Any()) return;

            var teachers = new List<Teacher>
            {
                new Teacher { Name = "Alice Martin", Email = "alice@example.com" },
                new Teacher { Name = "Bob Dupont", Email = "bob@example.com" }
            };

            var students = new List<Student>
            {
                new Student { Name = "John Doe", Email = "john@example.com" },
                new Student { Name = "Jane Smith", Email = "jane@example.com" }
            };

            var courses = new List<Course>
            {
                new Course { Title = "Web Development", Code = "WEB101", Credits = 5, Teacher = teachers[0] },
                new Course { Title = "Databases", Code = "DB201", Credits = 4, Teacher = teachers[1] }
            };

            db.Teachers.AddRange(teachers);
            db.Students.AddRange(students);
            db.Courses.AddRange(courses);
            db.SaveChanges();

            db.Enrollments.Add(new Enrollment { StudentId = students[0].Id, CourseId = courses[0].Id });
            db.SaveChanges();
        }
    }
}
