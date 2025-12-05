using Microsoft.AspNetCore.Mvc;
using LMS.Services.Interfaces;
using LMS.DTOs;

namespace LMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpGet]
        public async Task<ActionResult<List<CourseDto>>> GetCourses()
        {
            var courses = await _courseService.GetCourses();
            return Ok(courses);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CourseDto>> GetCourse(int id)
        {
            var course = await _courseService.GetCourse(id);
            if (course == null) return NotFound();
            return Ok(course);
        }

        [HttpPost]
        public async Task<ActionResult<CourseDto>> CreateCourse(CreateCourseDto courseDto)
        {
            var course = await _courseService.CreateCourse(courseDto);
            return CreatedAtAction(nameof(GetCourse), new { id = course.Id }, course);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<CourseDto>> UpdateCourse(int id, UpdateCourseDto courseDto)
        {
            var course = await _courseService.UpdateCourse(id, courseDto);
            if (course == null) return NotFound();
            return Ok(course);
        }

        // [HttpDelete("{id}")]
        // public async Task<ActionResult> DeleteCourse(int id)
        // {
        //     var result = await _courseService.DeleteCourse(id);
        //     if (!result) return NotFound();
        //     return NoContent();
        // }
    }
}