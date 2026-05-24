using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentAPI.Data;
using StudentAPI.Models;

namespace StudentAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/students
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetAll()
        {
            return await _context.Students.OrderByDescending(s => s.CreatedAt).ToListAsync();
        }

        // GET: api/students/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetById(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound(new { message = "Student not found." });
            return student;
        }

        // POST: api/students
        [HttpPost]
        public async Task<ActionResult<Student>> Create([FromBody] Student student)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Check duplicate roll number
            bool exists = await _context.Students.AnyAsync(s => s.RollNumber == student.RollNumber);
            if (exists) return Conflict(new { message = "Roll number already exists." });

            student.CreatedAt = DateTime.UtcNow;
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
        }

        // PUT: api/students/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Student updated)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound(new { message = "Student not found." });

            // Check roll number uniqueness (exclude self)
            bool duplicate = await _context.Students
                .AnyAsync(s => s.RollNumber == updated.RollNumber && s.Id != id);
            if (duplicate) return Conflict(new { message = "Roll number already in use." });

            student.Name       = updated.Name;
            student.RollNumber = updated.RollNumber;
            student.Department = updated.Department;
            student.Semester   = updated.Semester;
            student.Email      = updated.Email;
            student.CGPA       = updated.CGPA;

            await _context.SaveChangesAsync();
            return Ok(student);
        }

        // DELETE: api/students/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound(new { message = "Student not found." });

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Student deleted successfully." });
        }
    }
}
