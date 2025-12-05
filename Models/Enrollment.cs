namespace LMS.Models
{
    public class Enrollment
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;
        public string Status { get; set; } = "Enrolled";
        public DateTime EnrolledDate { get; set; } = DateTime.UtcNow;
        
        // Business logic methods
        public bool CanChangeStatus()
        {
            return Status != "Cancelled";
        }
        
        public bool IsCompleted()
        {
            return Status == "Completed";
        }
        
        public bool IsActive()
        {
            return Status == "Enrolled";
        }
        
        public TimeSpan GetEnrollmentDuration()
        {
            return DateTime.UtcNow - EnrolledDate;
        }
        
        public bool CanBeCancelled()
        {
            return IsActive() && GetEnrollmentDuration().TotalDays < 30;
        }
    }
}
