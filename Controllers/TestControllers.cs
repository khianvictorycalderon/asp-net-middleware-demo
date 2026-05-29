using Microsoft.AspNetCore.Mvc;

namespace asp_net_middleware_demo.Controllers;

[ApiController]
[Route("api")]
public class TestControllers : ControllerBase
{
    [HttpGet("test")]
    public IActionResult Test()
    {
        return Ok(new { message = "Yey! Your API is working!" });
    }

    [HttpPost("response")]
    public IActionResult VerifyResponse()
    {
        return Ok(new { message = "Protected endpoint reached!" });
    }
}