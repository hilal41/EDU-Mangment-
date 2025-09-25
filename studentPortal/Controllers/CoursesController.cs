using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using studentPortal.DTOs;
using studentPortal.Models;
using studentPortal.Repositories;

namespace studentPortal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Require authentication for all endpoints
    public class CoursesController : ControllerBase
    {
        private readonly ICourseRepository _courseRepository;
        private readonly IMapper _mapper;

        public CoursesController(ICourseRepository courseRepository, IMapper mapper)
        {
            _courseRepository = courseRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GetCourseDto>>> GetCourses()
        {
            try
            {
                var courses = await _courseRepository.GetAllAsync();
                var dtos = _mapper.Map<IEnumerable<GetCourseDto>>(courses);
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching courses", error = ex.Message });
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<GetCourseDto>> GetCourse(Guid id)
        {
            try
            {
                var course = await _courseRepository.GetByIdAsync(id);
                if (course == null)
                    return NotFound(new { message = "Course not found" });

                var dto = _mapper.Map<GetCourseDto>(course);
                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching the course", error = ex.Message });
            }
        }


        [HttpPost]
        public async Task<ActionResult<GetCourseDto>> CreateCourse(CreateCourseDto createCourseDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var entity = _mapper.Map<Course>(createCourseDto);
                var created = await _courseRepository.CreateAsync(entity);
                var dto = _mapper.Map<GetCourseDto>(created);
                return CreatedAtAction(nameof(GetCourse), new { id = dto.Id }, dto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while creating the course", error = ex.Message });
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<GetCourseDto>> UpdateCourse(Guid id, UpdateCourseDto updateCourseDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var existingCourse = await _courseRepository.GetByIdAsync(id);
                if (existingCourse == null)
                    return NotFound(new { message = "Course not found" });

                _mapper.Map(updateCourseDto, existingCourse);
                var updated = await _courseRepository.UpdateAsync(existingCourse);
                var dto = _mapper.Map<GetCourseDto>(updated);
                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating the course", error = ex.Message });
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteCourse(Guid id)
        {
            try
            {
                var existing = await _courseRepository.GetByIdAsync(id);
                if (existing == null)
                    return NotFound(new { message = "Course not found" });

                await _courseRepository.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the course", error = ex.Message });
            }
        }
    }
}
