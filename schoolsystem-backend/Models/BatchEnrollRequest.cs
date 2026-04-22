namespace schoolproject.Models
{
    public class BatchEnrollRequest
    {
       public List<string> StudentEmails { get; set; }
       public int CourseId { get; set; }
    }
}
