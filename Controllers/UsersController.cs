using Microsoft.AspNetCore.Mvc;
using LMS.Services.Interfaces;
using LMS.DTOs;

namespace LMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<ActionResult<List<UserDto>>> GetUsers()
        {
            var users = await _userService.GetUsers();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetUser(int id)
        {
            var user = await _userService.GetUser(id);
            if (user == null) return NotFound();    // HTTP 404
            return Ok(user);   // HTTP 200 with user data
        }

        [HttpPost]
        public async Task<ActionResult<UserDto>> CreateUser(CreateUserDto userDto)
        {
            try
            {
                var user = await _userService.CreateUser(userDto);
                return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UserDto>> UpdateUser(int id, UpdateUserDto userDto)
        {
            try
            {
                var user = await _userService.UpdateUser(id, userDto);
                if (user == null) return NotFound();  // HTTP 404 if user doesn't exist
                return Ok(user); 
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message); 
            }
        }

        // [HttpDelete("{id}")]
        // public async Task<ActionResult> DeleteUser(int id)
        // {
        //     var result = await _userService.DeleteUser(id);
        //     if (!result) return NotFound();
        //     return NoContent();  // HTTP 204 - Success with no content
        // }
    }
}