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
    public class TeachersController : ControllerBase
    {
        private readonly ITeacherRepository _teacherRepository;
        private readonly IMapper _mapper;

        public TeachersController(ITeacherRepository teacherRepository, IMapper mapper)
        {
            _teacherRepository = teacherRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GetTeacherDto>>> GetTeachers()
        {
            try
            {
                var teachers = await _teacherRepository.GetAllAsync();
                var dtos = _mapper.Map<IEnumerable<GetTeacherDto>>(teachers);
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching teachers", error = ex.Message });
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<GetTeacherDto>> GetTeacher(Guid id)
        {
            try
            {
                var teacher = await _teacherRepository.GetByIdAsync(id);
                if (teacher == null)
                    return NotFound(new { message = "Teacher not found" });

                var dto = _mapper.Map<GetTeacherDto>(teacher);
                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching the teacher", error = ex.Message });
            }
        }


        [HttpPost]
        public async Task<ActionResult<GetTeacherDto>> CreateTeacher(CreateTeacherDto createTeacherDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var entity = _mapper.Map<Teacher>(createTeacherDto);
                var created = await _teacherRepository.CreateAsync(entity);
                var dto = _mapper.Map<GetTeacherDto>(created);
                return CreatedAtAction(nameof(GetTeacher), new { id = dto.Id }, dto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while creating the teacher", error = ex.Message });
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<GetTeacherDto>> UpdateTeacher(Guid id, UpdateTeacherDto updateTeacherDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var existingTeacher = await _teacherRepository.GetByIdAsync(id);
                if (existingTeacher == null)
                    return NotFound(new { message = "Teacher not found" });

                _mapper.Map(updateTeacherDto, existingTeacher);
                var updated = await _teacherRepository.UpdateAsync(existingTeacher);
                var dto = _mapper.Map<GetTeacherDto>(updated);
                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating the teacher", error = ex.Message });
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteTeacher(Guid id)
        {
            try
            {
                var existing = await _teacherRepository.GetByIdAsync(id);
                if (existing == null)
                    return NotFound(new { message = "Teacher not found" });

                await _teacherRepository.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the teacher", error = ex.Message });
            }
        }
    }
}
