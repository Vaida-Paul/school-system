using schoolproject.Models;

namespace schoolproject.Mapping
{
    public static class DtoMapper
    {
        public static CourseResponseDto ToCourseResponse(Course course)
        {
            return new CourseResponseDto
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                CreatedDate = course.CreatedDate,
                Timetable = course.Timetable,
                Color = course.Color,
                ExamDate = course.ExamDate,
                Location = course.Location,
                TeacherName = course.Teacher != null
                    ? $"{course.Teacher.FirstName} {course.Teacher.LastName}"
                    : string.Empty
            };
        }

        public static StudentDto ToStudentDto(ApplicationUser user)
        {
            return new StudentDto
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName
            };
        }
        public static AttendanceResponseDto ToAttendanceResponse(Attendance a)
        {
            return new AttendanceResponseDto
            {
                Id = a.Id,
                IsPresent = a.IsPresent,
                ExtraPoints = a.ExtraPoints,
                Comment = a.Comment,
                AttendanceDate = a.AttendanceDate,
                CreatedDate = a.CreatedDate,
                CourseId = a.CourseId,
                CourseName = a.Course.Title,
                StudentName = $"{a.Student.FirstName} {a.Student.LastName}",
                TeacherName = $"{a.Teacher.FirstName} {a.Teacher.LastName}"
            };
        }
    }
}
