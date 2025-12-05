using LMS.DTOs;

namespace LMS.Services.Interfaces
{
    public interface ICourseService
    {
        Task<List<CourseDto>> GetCourses();
        Task<CourseDto?> GetCourse(int id);
        Task<CourseDto> CreateCourse(CreateCourseDto courseDto);
        Task<CourseDto?> UpdateCourse(int id, UpdateCourseDto courseDto);
        // Task<bool> DeleteCourse(int id);
    }
}