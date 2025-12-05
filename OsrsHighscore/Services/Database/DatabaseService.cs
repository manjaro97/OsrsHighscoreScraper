using OsrsHighscore.Handler;
using OsrsHighscore.Models;

namespace OsrsHighscore.Services;

public class DatabaseService(UserRepository databaseHandler) : IDatabaseService
{
    public async Task UpdateAllHighscorePositions()
    {
        List<User> allUsers = await databaseHandler.GetUsersAsync();

        int alivePosition = 1;
        int deadPosition = 1;

        foreach (var user in allUsers)
        {
            if (user.IsAlive)
            {
                user.AliveHighscorePos = alivePosition++;
            }
            else
            {
                user.DeathHighscorePos = deadPosition++;
            }
        }

        await databaseHandler.UpdateUsersAsync(allUsers);
    }

    public async Task<List<User>> PrintAllUsers()
    {
        List<User> allPlayers = await databaseHandler.GetUsersAsync();

        foreach (var player in allPlayers)
        {
            Console.WriteLine(player.ToString());
        }
        return allPlayers;
    }

    public async Task<List<User>> PrintDeadUsers()
    {
        List<User> deadPlayers = await databaseHandler.GetDeadUsersAsync();

        foreach (var player in deadPlayers)
        {
            Console.WriteLine(player.ToString());
        }
        return deadPlayers;
    }

    public async Task<List<User>> PrintMostRecentDeaths()
    {
        List<User> deadPlayers = await databaseHandler.GetRecentDeadUsersAsync();
        for(int i = 0; i < 500; i++)
        {
            Console.WriteLine(deadPlayers[i].ToString());
        }
        return deadPlayers;
    }

    public async Task<List<User>> PrintAliveUsers()
    {
        List<User> alivePlayers = await databaseHandler.GetAliveUsersAsync();

        foreach (User alivePlayer in alivePlayers)
        {
            Console.WriteLine(alivePlayer.ToString());
        }
        return alivePlayers;
    }

    public async Task<List<User>> GetDeadUsersByDateAsync(DateTime date)
    {
        return await databaseHandler.GetDeadUsersByDateAsync(date);
    }

    public async Task<List<User>> GetDeadUsersByMonthAsync(int month, int year)
    {
        return await databaseHandler.GetDeadUsersByMonthAsync(month, year);
    }
}
