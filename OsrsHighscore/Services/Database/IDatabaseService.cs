using OsrsHighscore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsrsHighscore.Services;

public interface IDatabaseService
{
    Task UpdateAllHighscorePositions();

    Task<List<User>> PrintAllUsers();

    Task<List<User>> PrintDeadUsers();

    Task<List<User>> PrintMostRecentDeaths();

    Task<List<User>> PrintAliveUsers();

    Task<List<User>> GetDeadUsersByDateAsync(DateTime date);

    Task<List<User>> GetDeadUsersByMonthAsync(int month, int year);
}
