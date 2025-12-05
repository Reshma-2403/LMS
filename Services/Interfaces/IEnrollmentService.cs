using LMS.DTOs;

namespace LMS.Services.Interfaces
{
    public interface IEnrollmentService
    {
        Task<EnrollmentDto> EnrollUser(CreateEnrollmentDto enrollmentDto);
        Task<EnrollmentDto?> UpdateEnrollmentStatus(int id, UpdateEnrollmentStatusDto statusDto);
        Task<List<EnrollmentDto>> GetEnrollmentsByUser(int userId);
        Task<List<EnrollmentDto>> GetEnrollmentsByCourse(int courseId);
    }
}