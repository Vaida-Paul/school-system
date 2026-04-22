using Microsoft.EntityFrameworkCore;
using schoolproject.Data;
using schoolproject.Mapping;
using schoolproject.Models;
using schoolproject.Services.Interfaces;

namespace schoolproject.Services
{
    public class StudentCourseService : IStudentCourseService
    {
        private readonly ApplicationDbContext _context;

        public StudentCourseService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CourseResponseDto>> GetStudentCoursesAsync(string studentId)
        {
            var courses = await _context.StudentCourses
                .Where(sc => sc.StudentId == studentId)
                .Include(sc => sc.Course)
                .ThenInclude(c => c.Teacher)
                .Select(sc => DtoMapper.ToCourseResponse(sc.Course))
                .ToListAsync();

            return courses;
        }
    }
}
