using LMS.Entities;
using LMS.DTOs;
using LMS.Repositories.Interfaces;
using LMS.Services.Interfaces;

namespace LMS.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentRepository _enrollmentRepository;
        private readonly IUserRepository _userRepository;
        private readonly ICourseRepository _courseRepository;

        public EnrollmentService(
            IEnrollmentRepository enrollmentRepository,
            IUserRepository userRepository,
            ICourseRepository courseRepository)
        {
            _enrollmentRepository = enrollmentRepository;
            _userRepository = userRepository;
            _courseRepository = courseRepository;
        }

        public async Task<EnrollmentDto> EnrollUser(CreateEnrollmentDto enrollmentDto)
        {
            // Check if user exists
            var user = await _userRepository.GetByIdAsync(enrollmentDto.UserId);
            if (user == null)
                throw new ArgumentException("User not found.");

            // Check if course exists
            var course = await _courseRepository.GetByIdAsync(enrollmentDto.CourseId);
            if (course == null)
                throw new ArgumentException("Course not found.");

            // Check if enrollment already exists
            if (await _enrollmentRepository.EnrollmentExistsAsync(enrollmentDto.UserId, enrollmentDto.CourseId))
                throw new ArgumentException("User is already enrolled in this course.");

            // Create enrollment

            var enrollment = new EnrollmentEntity
            {
                UserId = enrollmentDto.UserId,
                CourseId = enrollmentDto.CourseId,
                Status = "Enrolled",
                EnrolledDate = DateTime.UtcNow
            };

            var createdEnrollment = await _enrollmentRepository.CreateAsync(enrollment);
            return MapToDto(createdEnrollment);
        }

        public async Task<EnrollmentDto?> UpdateEnrollmentStatus(int id, UpdateEnrollmentStatusDto statusDto)
        {
            var validStatuses = new[] { "Enrolled", "Completed", "Cancelled" };
            if (!validStatuses.Contains(statusDto.Status))
                throw new ArgumentException("Invalid status. Must be: Enrolled, Completed, or Cancelled");

            var enrollment = await _enrollmentRepository.UpdateStatusAsync(id, statusDto.Status);
            if (enrollment == null) return null;

            // Reload enrollment with related data
            var fullEnrollment = await _enrollmentRepository.GetByIdAsync(id);
            return fullEnrollment != null ? MapToDto(fullEnrollment) : null;
        }

        public async Task<List<EnrollmentDto>> GetEnrollmentsByUser(int userId)
        {
            var enrollments = await _enrollmentRepository.GetByUserIdAsync(userId);
            return enrollments.Select(MapToDto).ToList();
        }

        public async Task<List<EnrollmentDto>> GetEnrollmentsByCourse(int courseId)
        {
            var enrollments = await _enrollmentRepository.GetByCourseIdAsync(courseId);
            return enrollments.Select(MapToDto).ToList();
        }

        private EnrollmentDto MapToDto(EnrollmentEntity enrollment)
        {
            return new EnrollmentDto
            {
                Id = enrollment.Id,
                UserId = enrollment.UserId,
                UserName = enrollment.User.Name,
                CourseId = enrollment.CourseId,
                CourseTitle = enrollment.Course.Title,
                Status = enrollment.Status,
                EnrolledDate = enrollment.EnrolledDate
            };
        }
    }
}