using System.Diagnostics;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using MyMvcApp.MyLogging;

namespace MyMvcApp.Controllers;

[Route("api/[controller]")]
//API Controller have a default functions that can validate fields if you just right required in DTO or models
[ApiController]
//Demo Controller for the Dependency Injections
public class DemoController : ControllerBase
{

    //1. Strongly Coupled /tighly coupled 
    // private readonly IMyLogger _myLogger;
    // public DemoController()
    // {
    //     _myLogger = new LogToDB();
    // }
    // [HttpGet]
    // public ActionResult Index()
    // {
    //     _myLogger.Log("Indexed Method Calling");
    //     return Ok();
    // }
    //2. loosely coupled 
   private readonly IMyLogger _myLogger;
    public DemoController(IMyLogger myLogger)
    {
        _myLogger = myLogger;
    }
    [HttpGet]
    public ActionResult Index()
    {
        _myLogger.Log("Indexed Method Calling");
        return Ok();
    }
}
