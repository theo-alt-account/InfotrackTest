using InfoTrackTest.Models;
using InfoTrackTest.Parsing;

namespace InfoTrackTest.Services;

public class SolicitorScraperService(IHttpClientFactory httpClientFactory, SolicitorHtmlParser parser, ILogger<SolicitorScraperService> logger)
{
    public async Task<IReadOnlyList<SolicitorResult>> ScrapeAsync(string location, CancellationToken ct = default)
    {
        var slug = location.ToLowerInvariant().Replace(" ", "+");
        var url = $"https://www.solicitors.com/conveyancing+{slug}.html";

        try
        {
            var client = httpClientFactory.CreateClient("SolicitorsClient");
            var html = await (await client.GetAsync(url, ct)).Content.ReadAsStringAsync(ct);
            return parser.Parse(html, location).ToList();
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Scrape failed for {Location}", location);
            return [];
        }
    }
}
