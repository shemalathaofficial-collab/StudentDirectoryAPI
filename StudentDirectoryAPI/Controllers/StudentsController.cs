using Microsoft.AspNetCore.Mvc;
using StudentDirectoryAPI.Models;
using System.Collections.Generic;

namespace StudentDirectoryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private static List<Student> students = new List<Student>
        {
             new Student { Id = 1, Name = "Anbu", Department = "IT", Age = 21 },
    new Student { Id = 2, Name = "Babu", Department = "CSE", Age = 22 },
    new Student { Id = 3, Name = "Chitra", Department = "ECE", Age = 20 }
        };
    
    [HttpGet]
        public IActionResult GetAllStudents()
        {
            return Ok(students);
        }

        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound("Student not found");
            }
            return Ok(student);
        }

        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            students.Add(student);

            return CreatedAtAction(nameof(GetStudentById), new { id = student.Id }, student);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound("Student not found");
            }
            students.Remove(student);
            return NoContent();
        }
    }
}