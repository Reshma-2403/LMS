using Microsoft.EntityFrameworkCore;
using LMS.Data;
using LMS.Entities;
using LMS.Repositories.Interfaces;

namespace LMS.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UserEntity>> GetAllAsync()
        
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<UserEntity?> GetByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<UserEntity> CreateAsync(UserEntity user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<UserEntity?> UpdateAsync(int id, UserEntity user)
        {
            var existingUser = await _context.Users.FindAsync(id);
            if (existingUser == null) return null;

            existingUser.Name = user.Name;
            existingUser.Email = user.Email;

            await _context.SaveChangesAsync();
            return existingUser;
        }

        // public async Task<bool> DeleteAsync(int id)
        // {
        //     var user = await _context.Users.FindAsync(id);
        //     if (user == null) return false;

        //     _context.Users.Remove(user);
        //     await _context.SaveChangesAsync();
        //     return true;
        // }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Users.AnyAsync(u => u.Id == id);
        }

        public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
        {
            return await _context.Users
                .AnyAsync(u => u.Email == email && (!excludeId.HasValue || u.Id != excludeId.Value));
        }
    }
}