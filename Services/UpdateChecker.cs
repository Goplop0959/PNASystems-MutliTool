using System.Net.Http;
using System.Reflection;
using System.Text.Json;

namespace PNASystems_MutliTool.Services;

public class UpdateChecker
{
    private const string Owner = "Goplop0959";
    private const string Repo = "PNASystems-MutliTool";
    private const string ApiUrl = $"https://api.github.com/repos/{Owner}/{Repo}/releases/latest";

    public string? LatestVersion { get; private set; }
    public string? ReleaseUrl { get; private set; }
    public bool IsUpdateAvailable { get; private set; }

    public async Task CheckForUpdatesAsync()
    {
        try
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("User-Agent", $"{Owner}/{Repo}");
            client.DefaultRequestHeaders.Add("Accept", "application/vnd.github.v3+json");

            var response = await client.GetStringAsync(ApiUrl);
            using var doc = JsonDocument.Parse(response);
            var root = doc.RootElement;

            if (root.TryGetProperty("tag_name", out var tagElement))
            {
                LatestVersion = tagElement.GetString()?.TrimStart('v');
            }

            if (root.TryGetProperty("html_url", out var urlElement))
            {
                ReleaseUrl = urlElement.GetString();
            }

            var currentVersion = Assembly.GetExecutingAssembly()
                .GetName()
                .Version;

            if (currentVersion != null && LatestVersion != null)
            {
                var cleanCurrent = $"{currentVersion.Major}.{currentVersion.Minor}.{currentVersion.Build}";
                IsUpdateAvailable = CompareVersions(LatestVersion, cleanCurrent) > 0;
            }
        }
        catch
        {
            IsUpdateAvailable = false;
            LatestVersion = null;
            ReleaseUrl = null;
        }
    }

    private static int CompareVersions(string a, string b)
    {
        var partsA = a.Split('.');
        var partsB = b.Split('.');

        var maxLen = Math.Max(partsA.Length, partsB.Length);
        for (int i = 0; i < maxLen; i++)
        {
            var va = i < partsA.Length && int.TryParse(partsA[i], out var x) ? x : 0;
            var vb = i < partsB.Length && int.TryParse(partsB[i], out var y) ? y : 0;

            if (va > vb) return 1;
            if (va < vb) return -1;
        }

        return 0;
    }
}
