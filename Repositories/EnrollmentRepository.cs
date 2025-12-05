using Microsoft.EntityFrameworkCore;
using LMS.Data;
using LMS.Entities;
using LMS.Repositories.Interfaces;

namespace LMS.Repositories
{
    public class EnrollmentRepository : IEnrollmentRepository
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EnrollmentEntity>> GetAllAsync()
        {
            return await _context.Enrollments
                .Include(e => e.User)
                .Include(e => e.Course)
                .ToListAsync();
        }

        public async Task<EnrollmentEntity?> GetByIdAsync(int id)
        {
            return await _context.Enrollments
                .Include(e => e.User)
                .Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<EnrollmentEntity> CreateAsync(EnrollmentEntity enrollment)
        {
            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();
            return enrollment;
        }

        public async Task<EnrollmentEntity?> UpdateStatusAsync(int id, string status)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment == null) return null;

            enrollment.Status = status;
            await _context.SaveChangesAsync();
            return enrollment;
        }

        // public async Task<bool> DeleteAsync(int id)
        // {
        //     var enrollment = await _context.Enrollments.FindAsync(id);
        //     if (enrollment == null) return false;

        //     _context.Enrollments.Remove(enrollment);
        //     await _context.SaveChangesAsync();
        //     return true;
        // }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Enrollments.AnyAsync(e => e.Id == id);
        }

        public async Task<bool> EnrollmentExistsAsync(int userId, int courseId)
        {
            return await _context.Enrollments
                .AnyAsync(e => e.UserId == userId && e.CourseId == courseId);
        }

        public async Task<IEnumerable<EnrollmentEntity>> GetByUserIdAsync(int userId)
        {
            return await _context.Enrollments
                .Include(e => e.User)
                .Include(e => e.Course)
                .Where(e => e.UserId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<EnrollmentEntity>> GetByCourseIdAsync(int courseId)
        {
            return await _context.Enrollments
                .Include(e => e.User)
                .Include(e => e.Course)
                .Where(e => e.CourseId == courseId)
                .ToListAsync();
        }
    }
}