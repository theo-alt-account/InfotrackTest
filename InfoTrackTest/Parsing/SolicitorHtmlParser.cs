using System.Text.RegularExpressions;
using InfoTrackTest.Models;

namespace InfoTrackTest.Parsing;

public class SolicitorHtmlParser
{
    public IEnumerable<SolicitorResult> Parse(string html, string location)
    {
        var blocks = Regex.Split(html, @"<div class=""result-item[^""]*"">", RegexOptions.IgnoreCase)
                          .Skip(1);

        foreach (var block in blocks)
        {
            var name = Regex.Match(block, @"<span class=""h2"">\s*([^<]+)").Groups[1].Value.Trim();
            var phone = Regex.Match(block, @"href=""tel:([^""]+)""").Groups[1].Value.Trim();
            var address = Regex.Match(block, @"<address>([^<]+)</address>").Groups[1].Value.Trim();
            var website = Regex.Match(block, @"target=""_blank""[^>]*href=""(https?://(?!www\.solicitors\.com)[^""]+)""").Groups[1].Value.Trim();
            var logoPath = Regex.Match(block, @"<img src=""(/logos/[^""]+)""").Groups[1].Value.Trim();
            var logo = logoPath.Length > 0 ? "https://www.solicitors.com" + logoPath : string.Empty;

            if (string.IsNullOrWhiteSpace(name)) continue;

            yield return new SolicitorResult
            {
                Name = name,
                Location = location,
                Phone = phone,
                Address = address,
                Website = website,
                Logo = logo,
            };
        }
    }
}
