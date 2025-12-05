using LMS.Entities;

namespace LMS.Repositories.Interfaces
{
    public interface IEnrollmentRepository
    {
        Task<IEnumerable<EnrollmentEntity>> GetAllAsync();
        Task<EnrollmentEntity?> GetByIdAsync(int id);
        Task<EnrollmentEntity> CreateAsync(EnrollmentEntity enrollment);
        Task<EnrollmentEntity?> UpdateStatusAsync(int id, string status);
        // Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> EnrollmentExistsAsync(int userId, int courseId);
        Task<IEnumerable<EnrollmentEntity>> GetByUserIdAsync(int userId);
        Task<IEnumerable<EnrollmentEntity>> GetByCourseIdAsync(int courseId);
    }
}