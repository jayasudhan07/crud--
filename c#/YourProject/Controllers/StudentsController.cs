using Microsoft.AspNetCore.Mvc;
using YourProject.Models;
using YourProject.Services;

namespace YourProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly StudentService _service;

        public StudentsController(StudentService service)
        {
            _service = service;
        }

        // 🔹 GET ALL
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAll());
        }

        // 🔹 GET BY ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var student = _service.GetById(id);
            if (student == null) return NotFound();
            return Ok(student);
        }

        // 🔹 CREATE
        [HttpPost]
        public IActionResult Create([FromBody] Student student)
        {
            if (string.IsNullOrWhiteSpace(student.Name))
            {
                return BadRequest("Name is required.");
            }

            var createdStudent = _service.Create(student);
            return CreatedAtAction(nameof(GetById), new { id = createdStudent.Id }, createdStudent);
        }

        // 🔹 UPDATE
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Student student)
        {
            if (string.IsNullOrWhiteSpace(student.Name))
            {
                return BadRequest("Name is required.");
            }

            var updatedStudent = _service.Update(id, student);
            if (updatedStudent == null)
            {
                return NotFound();
            }

            return Ok(updatedStudent);
        }

        // 🔹 DELETE
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _service.Delete(id);
            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}