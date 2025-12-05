using LMS.DTOs;

namespace LMS.Services.Interfaces
{
    public interface IUserService
    {
        Task<List<UserDto>> GetUsers();
        Task<UserDto?> GetUser(int id);
        Task<UserDto> CreateUser(CreateUserDto userDto);
        Task<UserDto?> UpdateUser(int id, UpdateUserDto userDto);
        
        // Task<bool> DeleteUser(int id);
    }
}