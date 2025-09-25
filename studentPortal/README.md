# Student Portal API

A comprehensive CRUD API for managing students, teachers, and courses using ASP.NET Core 8, Entity Framework Core, and SQL Server with the Repository Pattern.

## 🚀 Features

- **Full CRUD Operations**: Create, Read, Update, and Delete for Students, Teachers, and Courses
- **Repository Pattern**: Clean separation of concerns with repository abstraction
- **SQL Server Database**: Using Entity Framework Core with SQL Server
- **Data Validation**: Comprehensive input validation and error handling
- **AutoMapper Integration**: Clean DTO mapping
- **Dashboard Analytics**: Real-time statistics and reporting
- **Swagger Documentation**: Auto-generated API documentation
- **CORS Support**: Configured for Angular frontend integration

## 📊 Database Schema

### Students Table
- `Id` (Guid, Primary Key)
- `StudentId` (string, Unique, Auto-generated)
- `CarteDate` (DateTime, Auto-generated)
- `FullName` (string, Required)
- `DateOfBirth` (DateTime, Required)
- `Gender` (string, Required)
- `Nationality` (string, Required)
- `Address` (string, Required)
- `PhoneNumber` (string, Required)
- `Email` (string, Required, Unique)
- `ParentGuardianName` (string, Required)
- `ParentGuardianContactNumber` (string, Required)
- `GradeClassApplyingFor` (string, Required)
- `Department` (string, Optional)

### Teachers Table
- `Id` (Guid, Primary Key)
- `TeacherId` (string, Unique, Auto-generated)
- `CarteDate` (DateTime, Auto-generated)
- `FullName` (string, Required)
- `DateOfBirth` (DateTime, Required)
- `Gender` (string, Required)
- `Address` (string, Required)
- `PhoneNumber` (string, Required)
- `Email` (string, Required, Unique)
- `Qualifications` (string, Required)
- `SubjectsSpecialization` (string, Required)
- `YearsOfExperience` (int, Required)
- `EmploymentStartDate` (DateTime, Required)

### Courses Table
- `Id` (Guid, Primary Key)
- `CourseName` (string, Required)
- `CourseCode` (string, Required, Unique)
- `CourseDescription` (string, Required)
- `CourseDuration` (int, Required) - Duration in weeks
- `CreditHours` (int, Required)
- `Level` (string, Required) - Beginner, Intermediate, Advanced

## 🔗 API Endpoints

### Students
- `GET /api/students` - Get all students
- `GET /api/students/{id}` - Get student by ID
- `POST /api/students` - Create new student
- `PUT /api/students/{id}` - Update student
- `DELETE /api/students/{id}` - Delete student

### Teachers
- `GET /api/teachers` - Get all teachers
- `GET /api/teachers/{id}` - Get teacher by ID
- `POST /api/teachers` - Create new teacher
- `PUT /api/teachers/{id}` - Update teacher
- `DELETE /api/teachers/{id}` - Delete teacher

### Courses
- `GET /api/courses` - Get all courses
- `GET /api/courses/{id}` - Get course by ID
- `POST /api/courses` - Create new course
- `PUT /api/courses/{id}` - Update course
- `DELETE /api/courses/{id}` - Delete course

### Dashboard
- `GET /api/dashboard/stats` - Get basic statistics
- `GET /api/dashboard/summary` - Get complete dashboard summary
- `GET /api/dashboard/courses-by-level` - Get course distribution by level
- `GET /api/dashboard/students-by-department` - Get student distribution by department
- `GET /api/dashboard/health` - Health check endpoint

## 🛠️ Setup Instructions

1. **Prerequisites**
   - .NET 8.0 SDK
   - SQL Server (LocalDB or full instance)
   - Visual Studio 2022 or VS Code

2. **Database Setup**
   ```bash
   # Navigate to the project directory
   cd studentPortal
   
   # Create and apply migrations
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

3. **Run the Application**
   ```bash
   dotnet run
   ```

4. **Access Swagger UI**
   - Open your browser and navigate to: `https://localhost:7001/swagger`

## ⚙️ Configuration

The application uses the following connection string in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=DESKTOP-0VD29SN;Database=StudentPortalDB;Trusted_Connection=true;TrustServerCertificate=true;MultipleActiveResultSets=true"
  }
}
```

## 📁 Project Structure

```
studentPortal/
├── Controllers/
│   ├── StudentsController.cs
│   ├── TeachersController.cs
│   ├── CoursesController.cs
│   └── DashboardController.cs
├── Data/
│   └── ApplicationDbContext.cs
├── Models/
│   ├── Student.cs
│   ├── Teacher.cs
│   ├── Course.cs
│   └── Dashboard.cs
├── DTOs/
│   ├── CreateStudentDto.cs
│   ├── GetStudentDto.cs
│   ├── UpdateStudentDto.cs
│   ├── CreateTeacherDto.cs
│   ├── GetTeacherDto.cs
│   ├── UpdateTeacherDto.cs
│   ├── CreateCourseDto.cs
│   ├── GetCourseDto.cs
│   └── UpdateCourseDto.cs
├── Repositories/
│   ├── IRepository.cs
│   ├── IStudentRepository.cs
│   ├── StudentRepository.cs
│   ├── ITeacherRepository.cs
│   ├── TeacherRepository.cs
│   ├── ICourseRepository.cs
│   └── CourseRepository.cs
├── Mappings/
│   └── StudentMappingProfile.cs
├── Migrations/
├── Program.cs
├── appsettings.json
└── README.md
```

## 🧪 Testing

Use the provided `test-dashboard.http` file to test the API endpoints with tools like:
- Visual Studio Code REST Client extension
- Postman
- curl

## 🛡️ Error Handling

The API includes comprehensive error handling for:
- Validation errors with detailed messages
- Duplicate Student ID, Teacher ID, or Email
- Not found resources
- Database connection issues
- Consistent error response format

## 🔒 Security Considerations

- Input validation and sanitization
- SQL injection prevention through Entity Framework
- Proper error messages without exposing sensitive information
- CORS configuration for frontend integration

## 🎯 Key Improvements Made

- ✅ **Removed Service Layer**: Simplified architecture by removing unnecessary service layer
- ✅ **Consistent Error Handling**: All controllers now have uniform error handling
- ✅ **Clean Models**: Removed legacy properties and backward compatibility code
- ✅ **Repository Pattern**: Implemented base repository interface for consistency
- ✅ **Validation**: Comprehensive DTO validation with proper error messages
- ✅ **Documentation**: Updated README with current project structure
- ✅ **File Organization**: Cleaned up redundant test files and unused code

## 🚀 Future Enhancements

- Authentication and Authorization
- Logging and Monitoring
- Unit Tests
- Integration Tests
- API Versioning
- Caching
- Rate Limiting