using Backend.Services.Geet;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GreetController : ControllerBase
{
    private readonly IGreetingService _greet;

    public GreetController(IGreetingService greeting)
    {
        _greet = greeting;
    }

    [HttpGet]
    public IActionResult Get()
    {
        var stName =_greet.GetGreeting(name : "helloService");
        return Ok(stName);
    }
}