# EduLink.Api 🎓

A simple and efficient school management Web API built with ASP.NET Core 8 and Entity Framework Core using a Code-First approach. EduLink provides RESTful endpoints for managing students, teachers, courses, and student enrollments with automatic database setup and sample data seeding.

## Features

- 👨‍🎓 **Student Management**: Create, read, update, and delete student records
- 👨‍🏫 **Teacher Management**: Manage teacher information and assignments
- 📚 **Course Management**: Handle course creation and details
- 📝 **Enrollment System**: Link students with courses (many-to-many relationship)
- 🔄 **Automatic Database Creation**: No manual SQL scripts required
- 🌱 **Sample Data Seeding**: Comes with pre-populated test data
- 📖 **Swagger UI**: Interactive API documentation and testing

## Technology Stack

- **Framework**: ASP.NET Core 8
- **ORM**: Entity Framework Core (Code-First)
- **Database**: SQL Server Express / LocalDB
- **API Documentation**: Swagger/OpenAPI
- **IDE**: Visual Studio 2022

## Prerequisites

Before running this project, ensure you have the following installed:

- ✅ [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- ✅ [Visual Studio 2022](https://visualstudio.microsoft.com/) (recommended)
- ✅ SQL Server Express / LocalDB (installed automatically with Visual Studio)

> **Note**: No SQL scripts are needed - the database is created automatically using Entity Framework Core migrations.

## Installation & Setup

### 1. Clone the Repository
```bash
git clone https://github.com/amanjaiswal1818/EduLink-API.git
cd edulink-api
```

### 2. Open in Visual Studio
- Open the solution file `EduLink.Api.sln` in Visual Studio 2022
- Right-click the project → **Set as Startup Project**

### 3. Configure Launch Settings
From the top toolbar, select:
- **IIS Express** as the launch profile

### 4. Run the Project
Press `F5` or click the **Run** button

This will automatically:
1. ✅ Build the project
2. ✅ Create the database
3. ✅ Insert sample data (Students, Teachers, Courses)
4. ✅ Open Swagger UI in your default browser

## Using the API

### Swagger UI

After running the project, Swagger UI will open automatically at:
```
https://localhost:443xx/swagger/index.html
```

### Available Endpoints

#### Students
```http
GET    /api/Students           # Get all students
GET    /api/Students/{id}      # Get student by ID
POST   /api/Students           # Create new student
PUT    /api/Students/{id}      # Update student
DELETE /api/Students/{id}      # Delete student
```

#### Teachers
```http
GET    /api/Teachers           # Get all teachers
GET    /api/Teachers/{id}      # Get teacher by ID
POST   /api/Teachers           # Create new teacher
PUT    /api/Teachers/{id}      # Update teacher
DELETE /api/Teachers/{id}      # Delete teacher
```

#### Courses
```http
GET    /api/Courses            # Get all courses
GET    /api/Courses/{id}       # Get course by ID
POST   /api/Courses            # Create new course
PUT    /api/Courses/{id}       # Update course
DELETE /api/Courses/{id}       # Delete course
```

#### Enrollments
```http
POST   /api/Enrollments/enroll?studentId=1&courseId=1    # Enroll student in course
GET    /api/Enrollments                                   # Get all enrollments
DELETE /api/Enrollments/{id}                              # Remove enrollment
```

### Example Usage

**Enroll a student in a course:**
```http
POST /api/Enrollments/enroll?studentId=1&courseId=1
```

**Get all students:**
```http
GET /api/Students
```

## Database Information

### Entity Framework Core - Code First Approach

The project uses **EF Core Code-First**, which means:
- Database schema is defined by C# model classes
- Database is created automatically on first run
- No manual SQL scripts required

### Automatic Database Creation

The database is initialized using:
```csharp
db.Database.EnsureCreated();
```

### Sample Data Seeding

Default data is automatically inserted using:
```csharp
DbSeeder.Seed(db);
```

### Database Tables

| Table | Description |
|-------|-------------|
| **Students** | Student information and details |
| **Teachers** | Teacher profiles and information |
| **Courses** | Course details and descriptions |
| **Enrollments** | Many-to-many relationship between Students and Courses |

## Project Structure

```
EduLink.Api/
│
├── Controllers/
│   ├── StudentsController.cs      # Student CRUD operations
│   ├── TeachersController.cs      # Teacher CRUD operations
│   ├── CoursesController.cs       # Course CRUD operations
│   └── EnrollmentsController.cs   # Enrollment management
│
├── Data/
│   ├── AppDbContext.cs            # EF Core database context
│   └── DbSeeder.cs                # Sample data seeding
│
├── Models/
│   ├── Student.cs                 # Student entity
│   ├── Teacher.cs                 # Teacher entity
│   ├── Course.cs                  # Course entity
│   └── Enrollment.cs              # Enrollment entity
│
├── appsettings.json               # Configuration settings
├── Program.cs                     # Application entry point
└── launchSettings.json            # Launch profiles
```

## Configuration

### Connection String

The default connection string is configured in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=EduLinkDb;Trusted_Connection=true;"
  }
}
```

You can modify this to use a different SQL Server instance if needed.

## Development

### Adding New Entities

1. Create a new model class in the `Models/` folder
2. Add a `DbSet<YourEntity>` property to `AppDbContext.cs`
3. Create a controller in the `Controllers/` folder
4. The database will update automatically on next run

### Modifying Sample Data

Edit the `DbSeeder.cs` file in the `Data/` folder to customize the initial data.

## Troubleshooting

### Database Connection Issues
**Problem**: Cannot connect to LocalDB

**Solution**: 
- Ensure SQL Server Express/LocalDB is installed
- Verify connection string in `appsettings.json`
- Check SQL Server services are running

### Port Already in Use
**Problem**: Port 443xx is already in use

**Solution**: 
- Change the port in `launchSettings.json`
- Or stop other applications using the same port

### Swagger Not Opening
**Problem**: Swagger UI doesn't open automatically

**Solution**: 
- Manually navigate to `https://localhost:443xx/swagger`
- Ensure Swagger is enabled in `Program.cs`

## Future Enhancements

- [ ] Add authentication and authorization (JWT)
- [ ] Implement pagination for list endpoints
- [ ] Add filtering and sorting capabilities
- [ ] Include attendance tracking system
- [ ] Add grade management features
- [ ] Implement email notifications
- [ ] Add file upload for student/teacher profiles
- [ ] Create admin dashboard
- [ ] Add unit and integration tests

## Contributing

Contributions are welcome! Please follow these steps:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request



## Contact

For questions or support, please open an issue on GitHub.

---

Built with ❤️ using ASP.NET Core 8