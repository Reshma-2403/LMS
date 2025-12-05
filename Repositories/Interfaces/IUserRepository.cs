using LMS.Entities;

namespace LMS.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task <IEnumerable<UserEntity>> GetAllAsync();
        Task<UserEntity?> GetByIdAsync(int id);
        Task<UserEntity> CreateAsync(UserEntity user);
        Task<UserEntity?> UpdateAsync(int id, UserEntity user);
        // Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> EmailExistsAsync(string email, int? excludeId = null);  // Unique email check
    }
}