using OsrsHighscore.Models;

namespace OsrsHighscore.Services;

public interface IScraperService
{
    Task<List<User>> StartWebscraperOnPage(int startPage = 1, int stopPageNr = 400);
}
