using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MywebProject.models;

namespace MywebProject.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class StudentController : ControllerBase
    {
        // Database connection
        private readonly StudentDBContext _context;

        // Constructor
        public StudentController(StudentDBContext context)
        {
            _context = context;
        }

        // GET - Get all students
        [HttpGet("GetStudent")]
        public async Task<IEnumerable<Student>> GetStudents()
        {
            return await _context.Students.ToListAsync();
        }

        // POST - Add new student
        [HttpPost("AddStudent")]
        public async Task<ActionResult<Student>> AddStudent(Student objstudent)
        {
            _context.Students.Add(objstudent);
            await _context.SaveChangesAsync();

            return Ok("Student added successfully!");
        }

        // UPDATE - UPDATE the student by taking ID

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, Student objstudent) {
            var ExistingStudent = await _context.Students.FindAsync(id);
            if(ExistingStudent == null)
            {
                return NotFound();
            }
            ExistingStudent.Name = objstudent.Name;
            ExistingStudent.Course = objstudent.Course;         

            await _context.SaveChangesAsync();

            return Ok(ExistingStudent);
        }
        // Delete API
        // Find student by Id and
        // if find is true, remove the student
        // else return not found
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id) {
            var StudentDetails =await _context.Students.FindAsync(id);
            if(StudentDetails == null)
            {
                return NotFound();
            }
            _context.Students.Remove(StudentDetails);
            await _context.SaveChangesAsync();
            return Ok("Deleted Successfully");
        }

        //Delete API by Name
        [HttpDelete("Name/{Name}")]
        public async Task<IActionResult> DeleteStudentByName(string Name) {
            var studentdetails = await _context.Students.FirstOrDefaultAsync(obj => obj.Name==Name);
            if (studentdetails == null)
            {  return NotFound(); }
            _context.Students.Remove(studentdetails);
            await _context.SaveChangesAsync();
            return Ok("Deleted Succesfully");
        }
        //Update Api by name

        [HttpPatch("Name/{Name}")]
        public async Task<IActionResult> UpdateStudentByName(string Name,Student objstudent)
        {
            var studentdetails = await _context.Students.FirstOrDefaultAsync(obj => obj.Name == Name);
            if (studentdetails == null)
            { return NotFound(); }
            studentdetails.Course = objstudent.Course;
            studentdetails.Name = objstudent.Name;
            await _context.SaveChangesAsync();
            return Ok("Updated Succesfully");
        }
    }
}