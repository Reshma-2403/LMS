using LMS.Entities;
using LMS.DTOs;
using LMS.Repositories.Interfaces;
using LMS.Services.Interfaces;

namespace LMS.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepository;

        public CourseService(ICourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }

        public async Task<List<CourseDto>> GetCourses()
        {
            var courses = await _courseRepository.GetAllAsync();
            return courses.Select(c => new CourseDto
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                IsActive = c.IsActive
            }).ToList();
        }

        public async Task<CourseDto?> GetCourse(int id)
        {
            var course = await _courseRepository.GetByIdAsync(id);
            if (course == null) return null;

            return new CourseDto
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                IsActive = course.IsActive
            };
        }

        public async Task<CourseDto> CreateCourse(CreateCourseDto courseDto)
        {
            var course = new CourseEntity
            {
                Title = courseDto.Title,
                Description = courseDto.Description,
                IsActive = courseDto.IsActive
            };

            var createdCourse = await _courseRepository.CreateAsync(course);
            return new CourseDto
            {
                Id = createdCourse.Id,
                Title = createdCourse.Title,
                Description = createdCourse.Description,
                IsActive = createdCourse.IsActive
            };
        }

        public async Task<CourseDto?> UpdateCourse(int id, UpdateCourseDto courseDto)
        {
            var course = new CourseEntity
            {
                Title = courseDto.Title,
                Description = courseDto.Description,
                IsActive = courseDto.IsActive
            };

            var updatedCourse = await _courseRepository.UpdateAsync(id, course);
            if (updatedCourse == null) return null;

            return new CourseDto
            {
                Id = updatedCourse.Id,
                Title = updatedCourse.Title,
                Description = updatedCourse.Description,
                IsActive = updatedCourse.IsActive
            };
        }

        // public async Task<bool> DeleteCourse(int id)
        // {
        //     return await _courseRepository.DeleteAsync(id);
        // }
    }
}