using schoolproject.Models;

namespace schoolproject.Mapping
{
    public static class GradeMapper
    {
        public static GradeResponseDto ToResponse(Grade g)
        {
            return new GradeResponseDto
            {
                Id = g.Id,
                Mark = g.Mark,
                Comment = g.Comment,
                CreatedDate = g.CreatedDate,
                CourseId = g.CourseId,
                CourseName = g.Course.Title,
                StudentName = $"{g.Student.FirstName} {g.Student.LastName}",
                TeacherName = $"{g.Teacher.FirstName} {g.Teacher.LastName}"
            };
        }
    }
}
