using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using OsrsHighscore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsrsHighscore.Handler;

public class UserRepository(MyDbContext context)
{

    public async Task<User?> GetUserAsync(int id)
    {
        return await context.Users.FindAsync(id);
    }

    public async Task<List<User>> GetUsersAsync()
    {
        return await context.Users.ToListAsync();
    }

    public async Task AddUserAsync(User user)
    {
        // Check if a user with the same primary key already exists
        bool userExists = await context.Users.AnyAsync(u => u.Id == user.Id);

        if (!userExists)
        {
            // If the user doesn't exist, add the new user
            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();
        }
        // You can optionally handle the case where the user already exists, e.g., log an error or throw an exception
        else
        {
            await UpdateUserAsync(user);
            // Handle the case where the user already exists, e.g., log an error or throw an exception
            // Example: throw new Exception("User with the same primary key already exists.");
        }

        return;
    }

    public async Task UpdateUsersAsync(List<User> users)
    {
        context.Users.UpdateRange(users);
        await context.SaveChangesAsync();
    }

    public async Task UpdateUserAsync(User user)
    {
        context.Users.Update(user);
        await context.SaveChangesAsync();
        return;
    }

    public async Task<List<User>> GetAliveUsersAsync()
    {
        return await context.Users.Where(u => u.IsAlive).ToListAsync();
    }

    public async Task<List<User>> GetDeadUsersAsync()
    {
        return await context.Users.Where(u => !u.IsAlive).ToListAsync();
    }

    public async Task<List<User>> GetRecentDeadUsersAsync()
    {
        return await context.Users.Where(u => !u.IsAlive).OrderByDescending(u => u.DeathDate).ToListAsync();
    }

    public async Task<List<User>> GetDeadUsersByDateAsync(DateTime date)
    {
        return await context.Users.Where(u => !u.IsAlive && u.DeathDate != null && u.DeathDate.Value.Date == date.Date).ToListAsync();
    }

    public async Task<List<User>> GetDeadUsersByMonthAsync(int month, int year)
    {
        return await context.Users.Where(u => !u.IsAlive && u.DeathDate != null && u.DeathDate.Value.Month == month && u.DeathDate.Value.Year == year).ToListAsync();
    }

    //Get amount of users in database
    public async Task<int> GetUsersCountAsync()
    {
        return await context.Users.CountAsync();
    }
}
