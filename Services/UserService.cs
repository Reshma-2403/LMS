using LMS.Entities;
using LMS.DTOs;
using LMS.Repositories.Interfaces;
using LMS.Services.Interfaces;

namespace LMS.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<List<UserDto>> GetUsers()
        {
            var users = await _userRepository.GetAllAsync();
            return users.Select(u => new UserDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email
            }).ToList();
        }

        public async Task<UserDto?> GetUser(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return null;

            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
            };
        }

        public async Task<UserDto> CreateUser(CreateUserDto userDto)
        {
            // Check if email already exists
            if (await _userRepository.EmailExistsAsync(userDto.Email))
            {
                throw new ArgumentException("Email already exists.");
            }

            var user = new UserEntity
            {
                Name = userDto.Name,
                Email = userDto.Email
            };

            var createdUser = await _userRepository.CreateAsync(user);
            return new UserDto
            {
                Id = createdUser.Id,
                Name = createdUser.Name,
                Email = createdUser.Email
            };
        }

        public async Task<UserDto?> UpdateUser(int id, UpdateUserDto userDto)
        {
            // Check if email already exists for other users
            if (await _userRepository.EmailExistsAsync(userDto.Email, id))
            {
                throw new ArgumentException("Email already exists.");
            }

            var user = new UserEntity
            {
                Name = userDto.Name,
                Email = userDto.Email
            };

            var updatedUser = await _userRepository.UpdateAsync(id, user);
            if (updatedUser == null) return null;

            return new UserDto
            {
                Id = updatedUser.Id,
                Name = updatedUser.Name,
                Email = updatedUser.Email
            };
        }

        // public async Task<bool> DeleteUser(int id)
        // {
        //     return await _userRepository.DeleteAsync(id);
        // }
    }
}