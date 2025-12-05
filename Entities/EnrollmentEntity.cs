namespace LMS.Entities
{
    public class EnrollmentEntity
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public UserEntity User { get; set; } = null!; // Nested objects
        public int CourseId { get; set; }  
        public CourseEntity Course { get; set; } = null!;
        public string Status { get; set; } = "Enrolled"; 
        public DateTime EnrolledDate { get; set; } = DateTime.UtcNow;
    }
}