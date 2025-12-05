using OsrsHighscore.Handler;
using OsrsHighscore.Models;
using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;

namespace OsrsHighscore.Services;

public class ScraperService(UserRepository userRepository) : IScraperService
{
    private static readonly List<string> UserAgents =
    [
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/58.0.3029.110 Safari/537.3",
        "Mozilla/5.0 (Windows NT 6.1; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/41.0.2228.0 Safari/537.36",
        "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_10_2) AppleWebKit/600.3.18 (KHTML, like Gecko) Version/8.0.3 Safari/600.3.18",
        "Mozilla/5.0 (X11; Linux x86_64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/44.0.2403.157 Safari/537.36",
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/89.0.4389.82 Safari/537.36",
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:89.0) Gecko/20100101 Firefox/89.0",
        "Mozilla/5.0 (Macintosh; Intel Mac OS X 10.15; rv:89.0) Gecko/20100101 Firefox/89.0",
        "Mozilla/5.0 (X11; Ubuntu; Linux x86_64; rv:89.0) Gecko/20100101 Firefox/89.0",
        "Mozilla/5.0 (iPhone; CPU iPhone OS 14_6 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/14.0 Mobile/15E148 Safari/604.1",
        "Mozilla/5.0 (iPad; CPU OS 14_6 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/14.0 Mobile/15E148 Safari/604.1",
        "Mozilla/5.0 (Linux; Android 10; SM-G973F) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/89.0.4389.105 Mobile Safari/537.36",
        "Mozilla/5.0 (Linux; Android 10; Pixel 4 XL) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/89.0.4389.105 Mobile Safari/537.36",
        "Mozilla/5.0 (Windows NT 6.1; WOW64; rv:40.0) Gecko/20100101 Firefox/40.1",
        "Mozilla/5.0 (Macintosh; Intel Mac OS X 10.14; rv:40.0) Gecko/20100101 Firefox/40.1",
        "Mozilla/5.0 (Windows NT 6.3; WOW64; Trident/7.0; AS; rv:11.0) like Gecko",
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64; Trident/7.0; AS; rv:11.0) like Gecko",
        "Mozilla/5.0 (Windows NT 6.1; Win64; x64; Trident/7.0; AS; rv:11.0) like Gecko",
        "Mozilla/5.0 (Windows NT 10.0; WOW64; rv:45.0) Gecko/20100101 Firefox/45.0",
        "Mozilla/5.0 (X11; Ubuntu; Linux x86_64; rv:45.0) Gecko/20100101 Firefox/45.0",
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Edge/18.18363 Safari/537.36"
    ];

    private static readonly Random random = new Random();

    // Single static HttpClient instance - reused across all requests
    private static readonly HttpClient _httpClient = CreateHttpClient();

    private static HttpClient CreateHttpClient()
    {
        var handler = new SocketsHttpHandler
        {
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
            PooledConnectionLifetime = TimeSpan.FromMinutes(2) // Handle DNS changes
        };

        var client = new HttpClient(handler);

        // Set default headers that don't change per request
        client.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/webp,*/*;q=0.8");
        client.DefaultRequestHeaders.Add("Accept-Language", "en-US,en;q=0.5");
        client.DefaultRequestHeaders.Add("Accept-Encoding", "gzip, deflate, br");
        client.DefaultRequestHeaders.Add("Connection", "keep-alive");
        client.DefaultRequestHeaders.Add("Upgrade-Insecure-Requests", "1");

        return client;
    }

    public async Task<List<User>> StartWebscraperOnPage(int startPageNr = 1, int pageAmountToCheck = 400)
    {
        List<User> highscores = [];
        int playerAmount = Math.Abs((pageAmountToCheck - (startPageNr - 1)) * 25);
        int stopPage = startPageNr + pageAmountToCheck;

        while (startPageNr < stopPage)
        {
            // URL to be accessed
            string url = $"https://secure.runescape.com/m=hiscore_oldschool_hardcore_ironman/overall?page={startPageNr}";

            // Call the function to retrieve the content
            string content;
            while (true)
            {
                content = await GetHttpContentAsync(url);
                if (!FoundError(content))
                    break;
                else
                    await Task.Delay(5000);
            }

            List<string> extractedValues = GetAllHardcores(content);

            // Print the extracted values
            foreach (string value in extractedValues)
            {
                List<string> data = ExtractTDValues(value);

                User user = GetUser(data);
                await userRepository.AddUserAsync(user);
                highscores.Add(user);
            }
            startPageNr++;

            Console.WriteLine($"{highscores.Count}/{playerAmount} Players gathered..");

            // Random delay
            int delay = random.Next(25, 50);
            await Task.Delay(delay);
        }

        return highscores;
    }

    private bool FoundError(string htmlString)
    {
        // Use regular expression to check if the hiscore-death class is found
        string pattern = @"<title>Error - Old School RuneScape</title>";
        Regex regex = new(pattern, RegexOptions.Singleline);

        // Check if a match is found
        return regex.IsMatch(htmlString);
    }

    private User GetUser(List<string> data)
    {
        User user = new();
        user.Id = int.Parse(data[1].Replace(",", ""));
        user.Name = ExtractUsername(data[2]);
        user.IsAlive = CheckForHiscoreDeath(data[2]);
        if (!user.IsAlive)
        {
            user.DeathDate = ExtractPlayerDeathDate(data[2]);
        }
        user.TotalLevel = data[3];
        user.TotalXp = data[4];
        return user;
    }

    private async Task<string> GetHttpContentAsync(string url)
    {
        try
        {
            // Create a new request message with random User-Agent
            using var requestMessage = new HttpRequestMessage(HttpMethod.Get, url);
            string userAgent = UserAgents[random.Next(UserAgents.Count)];
            requestMessage.Headers.Add("User-Agent", userAgent);

            // Send request using the shared static HttpClient
            HttpResponseMessage response = await _httpClient.SendAsync(requestMessage);

            // Check if the request was successful
            response.EnsureSuccessStatusCode();

            // Read and return the content as a string
            return await response.Content.ReadAsStringAsync();
        }
        catch (HttpRequestException ex)
        {
            // Handle any exceptions that occurred during the HTTP request
            Console.WriteLine($"An error occurred: {ex.Message}");
            throw;
        }
    }

    private List<string> GetAllHardcores(string htmlString)
    {
        return ExtractPersonalHighscores(htmlString, "all");
    }
    private List<string> GetAllDeadHardcores(string htmlString)
    {
        return ExtractPersonalHighscores(htmlString, "dead");
    }
    private List<string> GetAllAliveHardcores(string htmlString)
    {
        return ExtractPersonalHighscores(htmlString, "alive");
    }
    private List<string> ExtractPersonalHighscores(string htmlString, string mode)
    {
        List<string> extractedValues = [];

        // Use regular expression to match content between <td> and </td>
        string pattern = "";
        if (mode.Equals("all"))
        {
            pattern = @"<tr class=""personal-hiscores__row.*?"">(.*?)</tr>";
        }
        else if (mode.Equals("dead"))
        {
            pattern = @"<tr class=""personal-hiscores__row personal-hiscores__row--dead"">(.*?)</tr>";
        }
        else if (mode.Equals("alive"))
        {
            pattern = @"<tr class=""personal-hiscores__row"">(.*?)</tr>";
        }
        else
        {
            throw new Exception("Choose mode");
        }
        Regex regex = new(pattern, RegexOptions.Singleline);

        // Find all matches
        MatchCollection matches = regex.Matches(htmlString);

        // Extract values from matches
        foreach (Match match in matches)
        {
            if (match.Groups.Count > 1)
            {
                string value = match.Groups[1].Value.Trim();
                extractedValues.Add(value);
            }
        }

        return extractedValues;
    }

    private List<string> ExtractTDValues(string htmlString)
    {
        List<string> extractedValues = [];

        // Use regular expression to match content between <td> and </td>
        string pattern = @"<td.*?>(.*?)</td>";
        Regex regex = new(pattern, RegexOptions.Singleline);

        // Find all matches
        MatchCollection matches = regex.Matches(htmlString);

        // Extract values from matches
        foreach (Match match in matches)
        {
            if (match.Groups.Count > 1)
            {
                string value = match.Groups[1].Value.Trim();
                extractedValues.Add(value);
            }
        }

        return extractedValues;
    }

    private string ExtractUsername(string htmlString)
    {
        // Use regular expression to extract user1 data from the href attribute
        string pattern = @"<a\s+href=""hiscorepersonal\?user1=(.*?)"".*?>";
        Regex regex = new(pattern, RegexOptions.Singleline);

        // Find the first match
        Match match = regex.Match(htmlString);

        // Check if a match is found and extract the user1 data
        if (match.Success && match.Groups.Count > 1)
        {
            string user1Data = match.Groups[1].Value.Trim();
            return user1Data;
        }

        return string.Empty; // Return empty string if no match is found
    }

    private bool CheckForHiscoreDeath(string htmlString)
    {
        // Use regular expression to check if the hiscore-death class is found
        string pattern = @"<img\s+class=""hiscore-death"".*?>";
        Regex regex = new(pattern, RegexOptions.Singleline);

        // Check if a match is found
        return !regex.IsMatch(htmlString);
    }

    private DateTime? ExtractPlayerDeathDate(string htmlString)
    {
        // Use regular expression to extract the "Player died" data and parse it as DateTime
        string pattern = @"Player died: (\d{2}-\w+-\d{4} \d{2}:\d{2})";
        Regex regex = new Regex(pattern, RegexOptions.Singleline);

        // Find the match
        Match match = regex.Match(htmlString);

        // Check if a match is found and extract the "Player died" data
        if (match.Success && match.Groups.Count > 1)
        {
            string deathDateString = match.Groups[1].Value.Trim();
            if (DateTime.TryParseExact(deathDateString, "dd-MMM-yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime deathDate))
            {
                return deathDate;
            }
        }

        return null; // Return null if no match is found or if parsing fails
    }
}
