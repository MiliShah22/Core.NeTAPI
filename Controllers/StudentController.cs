using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;

namespace MyMvcApp.Controllers;

[Route("api/[controller]")]
//API Controller have a default functions that can validate fields if you just right required in DTO or models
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
        //If you comment the [ApiController] and validate field manually then you can use the below code
        // if (!ModelState.IsValid)
        //     return BadRequest(ModelState);


        if (model == null)
            return BadRequest();

        //Custom Validation Directly adding error message to ModelState from controller

        // if (model.AdmissionDate < DateTime.Now)
        // {
        //     ModelState.AddModelError("AdmissionDate Error", "Please enter the valid date");
        //     return BadRequest(ModelState);
        // }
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
        //While you create new record use this status code 201
        //it will return the URL in Header and created new record object as well
        return CreatedAtRoute("GetStudentById", new { id = model.Id }, model);
        //return Ok(model);

    }
    [HttpPut("Update")]
    public ActionResult<StudentDTO> UpdateStudent([FromBody] StudentDTO model)
    {
        if (model == null || model.Id <= 0)
        {
            return BadRequest();
        }
        var existStudent = StudentRepostitory.Students.Where(s => s.Id == model.Id).FirstOrDefault();
        if (existStudent == null)
            return NotFound();
        existStudent.StudentName = model.StudentName;
        existStudent.Address = model.Address;
        existStudent.Email = model.Email;
        // No content for the update record
        return NoContent();
    }
}
