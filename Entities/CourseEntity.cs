namespace LMS.Entities
{
    public class CourseEntity
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public ICollection<EnrollmentEntity> Enrollments { get; set; } = new List<EnrollmentEntity>();
    }
}