namespace LMS.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        
        // Business logic methods
        public bool CanEnroll()
        {
            return IsActive;
        }
        
        public string GetShortDescription(int maxLength = 100)
        {
            if (string.IsNullOrEmpty(Description) || Description.Length <= maxLength)
                return Description;
                
            return Description.Substring(0, maxLength) + "...";
        }
        
        public bool IsTitleValid()
        {
            return !string.IsNullOrEmpty(Title) && Title.Length >= 3;
        }
    }
}