using schoolproject.Controllers;
using schoolproject.Models;

namespace schoolproject.Services.Interfaces
{
    public interface IEnrollmentService
    {
        Task<IEnumerable<StudentDto>> GetAllStudentsAsync();
        Task<IEnumerable<StudentWithCoursesDto>> GetTeacherStudentsAsync(string teacherId);
        Task<IEnumerable<CourseResponseDto>> GetTeacherCoursesAsync(string teacherId);

        Task EnrollStudentAsync(string teacherId, EnrollStudentRequest request);
        Task<object> BatchEnrollStudentsAsync(string teacherId, BatchEnrollRequest request);
    }

   


}

