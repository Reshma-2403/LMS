using LMS.Entities;

namespace LMS.Repositories.Interfaces
{
    public interface ICourseRepository
    {
        Task<IEnumerable<CourseEntity>> GetAllAsync();
        Task<CourseEntity?> GetByIdAsync(int id);
        Task<CourseEntity> CreateAsync(CourseEntity course);
        Task<CourseEntity?> UpdateAsync(int id, CourseEntity course);
        // Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}