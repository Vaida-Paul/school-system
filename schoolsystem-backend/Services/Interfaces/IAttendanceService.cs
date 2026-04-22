using schoolproject.Models;

namespace schoolproject.Services.Interfaces
{
    public interface IAttendanceService
    {
        Task<AttendanceResponseDto> AddAttendanceAsync(
            AttendanceCreateDto dto,
            string teacherId);

        Task<IEnumerable<AttendanceResponseDto>> AddBatchAttendanceAsync(
            IEnumerable<AttendanceCreateDto> dtos,
            string teacherId);

        Task<AttendanceResponseDto> GetByIdAsync(int id, string userId, IList<string> roles);

        Task<IEnumerable<AttendanceResponseDto>> GetTeacherAttendanceAsync(string teacherId);

        Task<IEnumerable<AttendanceResponseDto>> GetStudentAttendanceAsync(string studentId);

        Task UpdateAttendanceAsync(int id, AttendanceCreateDto dto, string teacherId);

        Task DeleteAttendanceAsync(int id, string teacherId);
    }
}
