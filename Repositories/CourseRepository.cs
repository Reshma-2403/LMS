using Microsoft.EntityFrameworkCore;
using LMS.Data;
using LMS.Entities;
using LMS.Repositories.Interfaces;

namespace LMS.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly ApplicationDbContext _context;

        public CourseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CourseEntity>> GetAllAsync()
        {
            return await _context.Courses.ToListAsync();
        }

        public async Task<CourseEntity?> GetByIdAsync(int id)
        {
            return await _context.Courses.FindAsync(id);
        }

        public async Task<CourseEntity> CreateAsync(CourseEntity course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            return course;
        }

        public async Task<CourseEntity?> UpdateAsync(int id, CourseEntity course)
        {
            var existingCourse = await _context.Courses.FindAsync(id);
            if (existingCourse == null) return null;

            existingCourse.Title = course.Title;
            existingCourse.Description = course.Description;
            existingCourse.IsActive = course.IsActive;

            await _context.SaveChangesAsync();
            return existingCourse;
        }

        // public async Task<bool> DeleteAsync(int id)
        // {
        //     var course = await _context.Courses.FindAsync(id);
        //     if (course == null) return false;

        //     _context.Courses.Remove(course);
        //     await _context.SaveChangesAsync();
        //     return true;
        // }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Courses.AnyAsync(c => c.Id == id);
        }
    }
}