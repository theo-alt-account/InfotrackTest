using InfoTrackTest.Parsing;

namespace InfoTrackTest.Services;

public class SearchService(SolicitorScraperService scraper)
{
    public async Task<IEnumerable<Models.SolicitorResult>> RunSearchAsync(IEnumerable<string> locations, CancellationToken ct = default)
    {
        var semaphore = new SemaphoreSlim(3, 3);

        var tasks = locations.Select(async loc =>
        {
            await semaphore.WaitAsync(ct);
            try { return await scraper.ScrapeAsync(loc, ct); }
            finally { semaphore.Release(); }
        });

        return (await Task.WhenAll(tasks)).SelectMany(r => r).ToList();
    }
}
