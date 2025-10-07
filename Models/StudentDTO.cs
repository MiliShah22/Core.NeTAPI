using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using MyMvcApp.Validators;

namespace MyMvcApp.Models;

public class StudentDTO
{
    [ValidateNever]
    public int Id { get; set; }
    //Custom Error message
    [Required(ErrorMessage = "Student Name is Required")]
    //Manage length validation 
    [StringLength(30)]
    public string StudentName { get; set; }
    [EmailAddress]
    public string Email { get; set; }
    [Required]
    public string Address { get; set; }
    // public string Password { get; set; }
    // [Compare(nameof(Password))]
    // public string ConfirmPassword { get; set; }
    // [DateCheck]
    //   public DateTime AdmissionDate { get; set; }
     
}
