using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AutoMapper;
using studentPortal.DTOs;
using studentPortal.Models;
using studentPortal.Repositories;

namespace studentPortal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Require authentication for all endpoints
    public class StudentsController : ControllerBase
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IMapper _mapper;

        public StudentsController(IStudentRepository studentRepository, IMapper mapper)
        {
            _studentRepository = studentRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GetStudentDto>>> GetStudents()
        {
            try
            {
                var students = await _studentRepository.GetAllAsync();
                var dtos = _mapper.Map<IEnumerable<GetStudentDto>>(students);
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching students", error = ex.Message });
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<GetStudentDto>> GetStudent(Guid id)
        {
            try
            {
                var student = await _studentRepository.GetByIdAsync(id);
                if (student == null)
                    return NotFound(new { message = "Student not found" });

                var dto = _mapper.Map<GetStudentDto>(student);
                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching the student", error = ex.Message });
            }
        }


        [HttpPost]
        public async Task<ActionResult<GetStudentDto>> CreateStudent(CreateStudentDto createStudentDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var entity = _mapper.Map<Student>(createStudentDto);
                var created = await _studentRepository.CreateAsync(entity);
                var dto = _mapper.Map<GetStudentDto>(created);
                return CreatedAtAction(nameof(GetStudent), new { id = dto.Id }, dto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while creating the student", error = ex.Message });
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<GetStudentDto>> UpdateStudent(Guid id, UpdateStudentDto updateStudentDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var existingStudent = await _studentRepository.GetByIdAsync(id);
                if (existingStudent == null)
                    return NotFound(new { message = "Student not found" });

                _mapper.Map(updateStudentDto, existingStudent);
                var updated = await _studentRepository.UpdateAsync(existingStudent);
                var dto = _mapper.Map<GetStudentDto>(updated);
                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating the student", error = ex.Message });
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteStudent(Guid id)
        {
            try
            {
                var existing = await _studentRepository.GetByIdAsync(id);
                if (existing == null)
                    return NotFound(new { message = "Student not found" });

                await _studentRepository.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the student", error = ex.Message });
            }
        }
    }
}
