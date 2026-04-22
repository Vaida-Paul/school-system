using schoolproject.Models;

namespace schoolproject.Services.Interfaces
{
    public interface IStudentCourseService
    {
        Task<IEnumerable<CourseResponseDto>> GetStudentCoursesAsync(string studentId);
    }
}
