using OsrsHighscore.Handler;
using OsrsHighscore.Services;

namespace OsrsHighscore;

public class OsrsHighscoreApp(IScraperService scraperService, IDatabaseService databaseService, UserRepository userRepository, MyDbContext myDbContext)
{
    public async Task Run()
    {
        //if (myDbContext.ShouldUpdate())
        //{
        //    await UpdateTop10000();
        //}

        await UpdateTop10000();
        await databaseService.PrintMostRecentDeaths();
        //await Console.Out.WriteLineAsync((await userRepository.GetUsersCountAsync()).ToString());

        //await databaseService.PrintDeadUsers();
        //await databaseService.PrintAliveUsers();
        await Console.Out.WriteLineAsync("Exit");
        await Console.In.ReadLineAsync();
    }

    private async Task UpdateTop10000()
    {
        //int usersCount = await userRepository.GetUsersCountAsync();

        //await scraperService.StartWebscraperOnPage(usersCount / 25, 200);
        await scraperService.StartWebscraperOnPage(1, 200);

        await Console.Out.WriteLineAsync("Updating Death Highscore Positions and Alive Highscore Positions");
        await databaseService.UpdateAllHighscorePositions();
    }

    private async Task GetDeadUsersByDateAsync()
    {
        DateTime date = new DateTime(2025, 10, 25);
        var users = await databaseService.GetDeadUsersByDateAsync(date);


    }

    private async Task GetDeadUsersByMonthAsync()
    {
        int month = 10;
        int year = 2025;
        var users = await databaseService.GetDeadUsersByMonthAsync(month, year);

    }

}
