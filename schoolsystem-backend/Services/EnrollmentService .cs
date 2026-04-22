using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using schoolproject.Controllers;
using schoolproject.Data;
using schoolproject.Models;
using schoolproject.Services.Interfaces;

namespace schoolproject.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public EnrollmentService(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IEnumerable<StudentDto>> GetAllStudentsAsync()
        {
            var studentsInRole = await _userManager.GetUsersInRoleAsync("Student");

            return studentsInRole.Select(s => new StudentDto
            {
                Id = s.Id,
                Email = s.Email,
                FirstName = s.FirstName,
                LastName = s.LastName
            });
        }

        public async Task<IEnumerable<StudentWithCoursesDto>> GetTeacherStudentsAsync(string teacherId)
        {
            var teacherCourseIds = await _context.Courses
                .Where(c => c.TeacherId == teacherId)
                .Select(c => c.Id)
                .ToListAsync();

            if (!teacherCourseIds.Any())
                return Enumerable.Empty<StudentWithCoursesDto>();

            var enrollments = await _context.StudentCourses
                .Where(sc => teacherCourseIds.Contains(sc.CourseId))
                .Include(sc => sc.Student)
                .Include(sc => sc.Course)
                    .ThenInclude(c => c.Teacher)
                .ToListAsync();

            return enrollments
                .GroupBy(sc => sc.StudentId)
                .Select(g => new StudentWithCoursesDto
                {
                    Id = g.First().Student.Id,
                    Email = g.First().Student.Email,
                    FirstName = g.First().Student.FirstName,
                    LastName = g.First().Student.LastName,
                    Courses = g.Select(e => new CourseResponseDto
                    {
                        Id = e.Course.Id,
                        Title = e.Course.Title,
                        Description = e.Course.Description,
                        CreatedDate = e.Course.CreatedDate,
                        TeacherName = $"{e.Course.Teacher.FirstName} {e.Course.Teacher.LastName}"
                    }).ToList()
                });
        }

        public async Task<IEnumerable<CourseResponseDto>> GetTeacherCoursesAsync(string teacherId)
        {
            return await _context.Courses
                .Where(c => c.TeacherId == teacherId)
                .Select(c => new CourseResponseDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    CreatedDate = c.CreatedDate,
                    TeacherName = $"{c.Teacher.FirstName} {c.Teacher.LastName}"
                })
                .ToListAsync();
        }

        public async Task EnrollStudentAsync(string teacherId, EnrollStudentRequest request)
        {
            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == request.CourseId && c.TeacherId == teacherId);

            if (course == null)
                throw new InvalidOperationException("Course not found or access denied");

            var student = await _userManager.FindByIdAsync(request.StudentId);
            if (student == null)
                throw new InvalidOperationException("Student not found");

            if (!await _userManager.IsInRoleAsync(student, "Student"))
                throw new InvalidOperationException("User is not a student");

            var exists = await _context.StudentCourses
                .AnyAsync(sc => sc.StudentId == student.Id && sc.CourseId == request.CourseId);

            if (exists)
                throw new InvalidOperationException("Student already enrolled");

            _context.StudentCourses.Add(new StudentCourse
            {
                StudentId = student.Id,
                CourseId = request.CourseId,
                EnrollmentDate = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
        }

        public async Task<object> BatchEnrollStudentsAsync(string teacherId, BatchEnrollRequest request)
        {
            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == request.CourseId && c.TeacherId == teacherId);

            if (course == null)
                throw new InvalidOperationException("Course not found or access denied");

            var results = new List<object>();

            foreach (var email in request.StudentEmails)
            {
                var student = await _userManager.FindByEmailAsync(email);

                if (student == null || !await _userManager.IsInRoleAsync(student, "Student"))
                {
                    results.Add(new { Email = email, Status = "Failed" });
                    continue;
                }

                if (await _context.StudentCourses.AnyAsync(sc =>
                        sc.StudentId == student.Id && sc.CourseId == request.CourseId))
                {
                    results.Add(new { Email = email, Status = "Skipped" });
                    continue;
                }

                _context.StudentCourses.Add(new StudentCourse
                {
                    StudentId = student.Id,
                    CourseId = request.CourseId,
                    EnrollmentDate = DateTime.UtcNow
                });

                results.Add(new { Email = email, Status = "Success" });
            }

            await _context.SaveChangesAsync();

            return new
            {
                CourseTitle = course.Title,
                EnrollmentResults = results
            };
        }
    }
}
