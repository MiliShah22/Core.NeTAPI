using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;

namespace MyMvcApp.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StudentController : ControllerBase
{
    //Use the Custom Route Name
    [HttpGet("All")]
    public IEnumerable<StudentDTO> GetStudents()
    {
        //   var students = new List<StudentDTO>();
        // foreach (var item in StudentRepostitory.Students)
        // {
        //     StudentDTO obj = new StudentDTO()
        //     {
        //         Id = item.Id,
        //         StudentName = item.StudentName,
        //         Email = item.Email,
        //         Address = item.Address
        //     };
        //     students.Add(obj);
        // }

        var students = StudentRepostitory.Students.Select(item => new StudentDTO()
        {
            Id = item.Id,
            StudentName = item.StudentName,
            Email = item.Email,
            Address = item.Address
        });
        return students;
    }
    [HttpGet("{id:int}", Name = "GetStudentById")]
    public ActionResult<Student?> GetStudentByID(int id)
    {
        if (id <= 0)
        {
            return BadRequest();
        }
        var student = StudentRepostitory.Students.Where(n => n.Id == id).FirstOrDefault();
        if (student == null)
            return NotFound($"The student with id {id} not found");
        return Ok(student);
    }
    [HttpGet]
    [Route("{name}", Name = "GetStudentByName")]
    public ActionResult<Student> GetStudentByName(string name)
    {
        if (string.IsNullOrEmpty(name))
            return BadRequest();
        var student = StudentRepostitory.Students.Where(n => n.StudentName == name).FirstOrDefault();
        if (student == null)
            return NotFound($"The student with name {name} not found");
        return Ok(student);
    }
    [HttpDelete("{id:int}")]
    [ProducesResponseType(200)]//Documentation For the Responses code
    [ProducesResponseType(404)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)] //Another Way to Do Documentation
    public ActionResult<bool> DeleteStudentByID(int id)
    {
        if (id <= 0)
            return BadRequest();
        var student = StudentRepostitory.Students.Where(n => n.Id == id).FirstOrDefault();
        if (student == null)
            return NotFound($"The student with id {id} not found");
        StudentRepostitory.Students.Remove(student); // remove from list
        return Ok(true); // HTTP 204 (success, no body)

    }

    [HttpPost("create")]

    public ActionResult<StudentDTO> CreateStudent([FromBody] StudentDTO model)
    {
        if (model == null)
            return BadRequest();
        int lastId = StudentRepostitory.Students.LastOrDefault()?.Id ?? 0;

        Student student = new Student
        {
            Id = lastId + 1,
            StudentName = model.StudentName,
            Address = model.Address,
            Email = model.Email
        };
        StudentRepostitory.Students.Add(student);
        model.Id = student.Id;
        return Ok(model);

    }

}
