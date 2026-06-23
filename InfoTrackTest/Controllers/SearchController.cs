using InfoTrackTest.Services;
using Microsoft.AspNetCore.Mvc;

namespace InfoTrackTest.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SearchController(SearchService searchService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> RunSearch([FromBody] RunSearchRequest req, CancellationToken ct)
    {
        var results = await searchService.RunSearchAsync(req.Locations, ct);
        return Ok(results);
    }
}

public record RunSearchRequest(List<string> Locations);
