using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using schoolproject.Data;
using schoolproject.Mapping;
using schoolproject.Models;
using schoolproject.Services.Interfaces;

namespace schoolproject.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AttendanceService(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<AttendanceResponseDto> AddAttendanceAsync(
            AttendanceCreateDto dto,
            string teacherId)
        {
            var student = await _userManager.FindByIdAsync(dto.StudentId)
                ?? throw new KeyNotFoundException("Student not found");

            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == dto.CourseId && c.TeacherId == teacherId)
                ?? throw new UnauthorizedAccessException("Course not accessible");

            var enrolled = await _context.StudentCourses.AnyAsync(sc =>
                sc.CourseId == dto.CourseId && sc.StudentId == dto.StudentId);

            if (!enrolled)
                throw new InvalidOperationException("Student not enrolled");

            var exists = await _context.Attendances.AnyAsync(a =>
                a.CourseId == dto.CourseId &&
                a.StudentId == dto.StudentId &&
                a.AttendanceDate == dto.AttendanceDate.Date);

            if (exists)
                throw new InvalidOperationException("Attendance already exists");

            var attendance = new Attendance
            {
                IsPresent = dto.IsPresent,
                ExtraPoints = dto.ExtraPoints,
                Comment = dto.Comment,
                AttendanceDate = dto.AttendanceDate.Date,
                CourseId = dto.CourseId,
                StudentId = dto.StudentId,
                TeacherId = teacherId,
                CreatedDate = DateTime.UtcNow
            };

            _context.Attendances.Add(attendance);
            await _context.SaveChangesAsync();

            return await BuildResponse(attendance);
        }

        public async Task<IEnumerable<AttendanceResponseDto>> AddBatchAttendanceAsync(
            IEnumerable<AttendanceCreateDto> dtos,
            string teacherId)
        {
            var results = new List<AttendanceResponseDto>();

            foreach (var dto in dtos)
            {
                try
                {
                    var result = await AddAttendanceAsync(dto, teacherId);
                    results.Add(result);
                }
                catch
                {
                    // skip invalid records
                }
            }

            return results;
        }

        public async Task<AttendanceResponseDto> GetByIdAsync(
            int id,
            string userId,
            IList<string> roles)
        {
            var query = _context.Attendances
                .Include(a => a.Course)
                .Include(a => a.Student)
                .Include(a => a.Teacher)
                .AsQueryable();

            if (roles.Contains("Student") && !roles.Contains("Teacher"))
                query = query.Where(a => a.StudentId == userId);

            if (roles.Contains("Teacher") && !roles.Contains("Student"))
                query = query.Where(a => a.TeacherId == userId);

            var attendance = await query.FirstOrDefaultAsync(a => a.Id == id)
                ?? throw new KeyNotFoundException();

            return DtoMapper.ToAttendanceResponse(attendance);
        }

        public async Task<IEnumerable<AttendanceResponseDto>> GetTeacherAttendanceAsync(string teacherId)
        {
            var attendances = await _context.Attendances
                .Include(a => a.Course)
                .Include(a => a.Student)
                .Include(a => a.Teacher)
                .Where(a => a.TeacherId == teacherId)
                .OrderByDescending(a => a.AttendanceDate)
                .ToListAsync();

            return attendances.Select(DtoMapper.ToAttendanceResponse);
        }

        public async Task<IEnumerable<AttendanceResponseDto>> GetStudentAttendanceAsync(string studentId)
        {
            var attendances = await _context.Attendances
                .Include(a => a.Course)
                .Include(a => a.Student)
                .Include(a => a.Teacher)
                .Where(a => a.StudentId == studentId)
                .OrderByDescending(a => a.AttendanceDate)
                .ToListAsync();

            return attendances.Select(DtoMapper.ToAttendanceResponse);
        }

        public async Task UpdateAttendanceAsync(int id, AttendanceCreateDto dto, string teacherId)
        {
            var attendance = await _context.Attendances
                .FirstOrDefaultAsync(a => a.Id == id && a.TeacherId == teacherId)
                ?? throw new KeyNotFoundException();

            attendance.IsPresent = dto.IsPresent;
            attendance.ExtraPoints = dto.ExtraPoints;
            attendance.Comment = dto.Comment;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAttendanceAsync(int id, string teacherId)
        {
            var attendance = await _context.Attendances
                .FirstOrDefaultAsync(a => a.Id == id && a.TeacherId == teacherId)
                ?? throw new KeyNotFoundException();

            _context.Attendances.Remove(attendance);
            await _context.SaveChangesAsync();
        }

        private async Task<AttendanceResponseDto> BuildResponse(Attendance attendance)
        {
            var full = await _context.Attendances
                .Include(a => a.Course)
                .Include(a => a.Student)
                .Include(a => a.Teacher)
                .FirstAsync(a => a.Id == attendance.Id);

            return DtoMapper.ToAttendanceResponse(full);
        }
    }
}
