using schoolproject.Models;

namespace schoolproject.Services.Interfaces
{
    public interface IGradeService
    {
        Task<GradeResponseDto> AddGradeAsync(string teacherId, GradeCreateDto dto);
        Task<GradeResponseDto?> GetGradeByIdAsync(int gradeId, string userId, IList<string> roles);

        Task<IEnumerable<GradeResponseDto>> GetTeacherGradesAsync(string teacherId);
        Task<IEnumerable<GradeResponseDto>> GetTeacherCourseGradesAsync(string teacherId, int courseId);

        Task<IEnumerable<GradeResponseDto>> GetStudentGradesAsync(string studentId);
        Task<IEnumerable<GradeResponseDto>> GetStudentCourseGradesAsync(string studentId, int courseId);

        Task<bool> UpdateGradeAsync(int gradeId, string teacherId, GradeCreateDto dto);
        Task<bool> DeleteGradeAsync(int gradeId, string teacherId);
    }
}
