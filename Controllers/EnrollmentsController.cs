using Microsoft.AspNetCore.Mvc;
using LMS.Services.Interfaces;
using LMS.DTOs;

namespace LMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;

        public EnrollmentsController(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        [HttpPost]
        public async Task<ActionResult<EnrollmentDto>> EnrollUser(CreateEnrollmentDto enrollmentDto)
        {
            try
            {
                var enrollment = await _enrollmentService.EnrollUser(enrollmentDto);
                return CreatedAtAction(nameof(GetEnrollmentsByUser), new { userId = enrollment.UserId }, enrollment);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}/status")]
        public async Task<ActionResult<EnrollmentDto>> UpdateEnrollmentStatus(int id, UpdateEnrollmentStatusDto statusDto)
        {
            try
            {
                var enrollment = await _enrollmentService.UpdateEnrollmentStatus(id, statusDto);
                if (enrollment == null) return NotFound();
                return Ok(enrollment);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<List<EnrollmentDto>>> GetEnrollmentsByUser(int userId)
        {
            var enrollments = await _enrollmentService.GetEnrollmentsByUser(userId);
            return Ok(enrollments);
        }

        [HttpGet("course/{courseId}")]
        public async Task<ActionResult<List<EnrollmentDto>>> GetEnrollmentsByCourse(int courseId)
        {
            var enrollments = await _enrollmentService.GetEnrollmentsByCourse(courseId);
            return Ok(enrollments);
        }
    }
}