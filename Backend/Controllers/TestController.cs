using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    [HttpGet (template:"/Testapi")]
    public IActionResult Gettest()
    {
        return Ok(new
        {
            status = "OK",
            msg = "Testing response"
        });
    }
}