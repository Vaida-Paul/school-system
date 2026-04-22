using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using schoolproject.Data;
using schoolproject.Mapping;
using schoolproject.Models;
using schoolproject.Services.Interfaces;

namespace schoolproject.Services
{
    public class GradeService : IGradeService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public GradeService(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<GradeResponseDto> AddGradeAsync(string teacherId, GradeCreateDto dto)
        {
            var student = await _userManager.FindByIdAsync(dto.StudentId)
                ?? throw new KeyNotFoundException("Student not found");

            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == dto.CourseId && c.TeacherId == teacherId)
                ?? throw new UnauthorizedAccessException("Invalid course");

            var enrolled = await _context.StudentCourses
                .AnyAsync(sc => sc.CourseId == dto.CourseId && sc.StudentId == dto.StudentId);

            if (!enrolled)
                throw new InvalidOperationException("Student not enrolled");

            var grade = new Grade
            {
                Mark = dto.Mark,
                Comment = dto.Comment,
                CourseId = dto.CourseId,
                StudentId = dto.StudentId,
                TeacherId = teacherId,
                CreatedDate = DateTime.UtcNow
            };

            _context.Grades.Add(grade);
            await _context.SaveChangesAsync();

            return await LoadGradeDtoAsync(grade.Id);
        }

        public async Task<GradeResponseDto?> GetGradeByIdAsync(int gradeId, string userId, IList<string> roles)
        {
            var query = _context.Grades
                .Include(g => g.Course)
                .Include(g => g.Student)
                .Include(g => g.Teacher)
                .AsQueryable();

            if (roles.Contains("Student") && !roles.Contains("Teacher"))
                query = query.Where(g => g.StudentId == userId);

            if (roles.Contains("Teacher") && !roles.Contains("Student"))
                query = query.Where(g => g.TeacherId == userId);

            var grade = await query.FirstOrDefaultAsync(g => g.Id == gradeId);
            return grade == null ? null : GradeMapper.ToResponse(grade);
        }

        public async Task<IEnumerable<GradeResponseDto>> GetTeacherGradesAsync(string teacherId)
        {
            var grades =  await _context.Grades
                .Include(g => g.Course)
                .Include(g => g.Student)
                .Include(g => g.Teacher)
                .Where(g => g.TeacherId == teacherId)
                .OrderByDescending(g => g.CreatedDate)
                .ToListAsync();
            return grades.Select(GradeMapper.ToResponse);
        }

        public async Task<IEnumerable<GradeResponseDto>> GetTeacherCourseGradesAsync(string teacherId, int courseId)
        {
            var grades = await _context.Grades
                .Include(g => g.Course)
                .Include(g => g.Student)
                .Include(g => g.Teacher)
                .Where(g => g.TeacherId == teacherId && g.CourseId == courseId)
                .OrderByDescending(g => g.CreatedDate)
                .ToListAsync();

            return grades.Select(GradeMapper.ToResponse);
        }

        public async Task<IEnumerable<GradeResponseDto>> GetStudentGradesAsync(string studentId)
        {
            var grades =  await _context.Grades
                .Include(g => g.Course)
                .Include(g => g.Student)
                .Include(g => g.Teacher)
                .Where(g => g.StudentId == studentId)
                .OrderByDescending(g => g.CreatedDate)
                .ToListAsync();

            return grades.Select(GradeMapper.ToResponse);
        }

        public async Task<IEnumerable<GradeResponseDto>> GetStudentCourseGradesAsync(string studentId, int courseId)
        {
            var enrolled = await _context.StudentCourses
                .AnyAsync(sc => sc.StudentId == studentId && sc.CourseId == courseId);

            if (!enrolled)
                throw new UnauthorizedAccessException();

            var grades = await _context.Grades
                .Include(g => g.Course)
                .Include(g => g.Student)
                .Include(g => g.Teacher)
                .Where(g => g.StudentId == studentId && g.CourseId == courseId)
                .OrderByDescending(g => g.CreatedDate)
                .ToListAsync();

            return grades.Select(GradeMapper.ToResponse);
        }

        public async Task<bool> UpdateGradeAsync(int gradeId, string teacherId, GradeCreateDto dto)
        {
            var grade = await _context.Grades
                .FirstOrDefaultAsync(g => g.Id == gradeId && g.TeacherId == teacherId);

            if (grade == null) return false;

            grade.Mark = dto.Mark;
            grade.Comment = dto.Comment;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteGradeAsync(int gradeId, string teacherId)
        {
            var grade = await _context.Grades
                .FirstOrDefaultAsync(g => g.Id == gradeId && g.TeacherId == teacherId);

            if (grade == null) return false;

            _context.Grades.Remove(grade);
            await _context.SaveChangesAsync();

            return true;
        }

        private async Task<GradeResponseDto> LoadGradeDtoAsync(int gradeId)
        {
            var grade = await _context.Grades
                .Include(g => g.Course)
                .Include(g => g.Student)
                .Include(g => g.Teacher)
                .FirstAsync(g => g.Id == gradeId);

            return GradeMapper.ToResponse(grade);
        }
    }
}
