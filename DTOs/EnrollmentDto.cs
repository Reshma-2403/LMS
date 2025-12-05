namespace LMS.DTOs
{
    public class EnrollmentDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty; // Flattened properties
        public int CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime EnrolledDate { get; set; }
    }
    public class CreateEnrollmentDto
    {
        public int UserId { get; set; }
        public int CourseId { get; set; }
    }

    public class UpdateEnrollmentStatusDto
    {
        public string Status { get; set; } = string.Empty;
    }
}