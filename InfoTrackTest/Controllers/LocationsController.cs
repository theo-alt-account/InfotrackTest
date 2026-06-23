using Microsoft.AspNetCore.Mvc;

namespace InfoTrackTest.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LocationsController : ControllerBase
{
    private static readonly string[] Locations =
        ["London", "Birmingham", "Leeds", "Manchester", "Sheffield", "Bradford", "Liverpool", "Bristol"];

    [HttpGet]
    public IActionResult GetAll() => Ok(Locations);
}
