# OSRS Hardcore Ironman Highscore Tracker

A .NET 8 console application that scrapes and tracks Old School RuneScape (OSRS) Hardcore Ironman highscores data, monitoring both alive and deceased players.

## Overview

This application automatically scrapes the top players from the official OSRS Hardcore Ironman highscores and stores the data in a SQL Server database. It tracks player rankings, total levels, experience points, death dates, and maintains separate highscore positions for alive and deceased players.

## Features

- **Automated Scraping**: Scrapes OSRS Hardcore Ironman highscores from the official RuneScape website
- **Smart Updates**: Only updates when more than 12 hours have passed since the last update (optional)
- **Player Tracking**: Monitors player status (alive/dead), death dates, total level, and experience
- **Dual Rankings**: Maintains separate highscore positions for alive and deceased players
- **Death Analytics**: Query players who died on specific dates or during specific months
- **Error Handling**: Includes retry logic with delays to handle rate limiting
- **User Agent Rotation**: Uses 20 different user agents to avoid detection
- **HTTP Client Optimization**: Single static HttpClient instance with connection pooling for better performance

## Prerequisites

- .NET 8 SDK
- SQL Server (configured to run on `localhost\MSSQLSERVER01`)
- Database named `OsrsHighscore`

## Database Schema

### Users Table
- `Id` (int, PK): Player's overall highscore position
- `Name` (string): Player username
- `IsAlive` (bool): Current player status
- `AliveHighscorePos` (int?): Position among alive players
- `DeathHighscorePos` (int?): Position among deceased players
- `DeathDate` (DateTime?): Date and time of death (format: `dd-MMM-yyyy HH:mm`)
- `TotalLevel` (string): Player's total level
- `TotalXp` (string): Player's total experience points

### MetaData Table
- `Id` (int, PK): Record identifier (always 1)
- `LastUpdated` (DateTime): Timestamp of last successful update (UTC)

## Configuration

Update the connection string in `MyDbContext.cs` if your SQL Server configuration differs:

``csharp
string connectionString = "Server=localhost\\MSSQLSERVER01;Database=OsrsHighscore;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;";
``

## Setup

1. **Clone the repository**

2. **Restore dependencies**
   ``sh
   dotnet restore
   ``n
3. **Apply database migrations**
   ``sh
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ``n
4. **Build the project**
   ``sh
   dotnet build
   ``

## Usage

### Run the Application

``sh
dotnet run
``

The application will:
1. Check if an update is needed (optional - currently commented out in code)
2. Scrape 200 pages of the Hardcore Ironman highscores (~5,000 players)
3. Update death highscore positions for deceased players
4. Update alive highscore positions for living players
5. Display the 500 most recent deaths
6. Wait for user input before exiting

### How It Works

1. **Scraping**: The `ScraperService` fetches highscore pages and extracts player data using regex patterns
2. **Storage**: Player data is saved to the database via `UserRepository`
3. **Ranking**: The `DatabaseService` assigns proper highscore positions based on player status
4. **Throttling**: Random delays (25-50ms) between requests prevent rate limiting
5. **Update Tracking**: The `MetaData` table automatically tracks when updates occur via DbContext save interceptor

## Architecture

### Dependency Injection
The application uses **Autofac** for dependency injection and service registration.

### Core Components

- **OsrsHighscoreApp**: Main application orchestrator
- **ScraperService**: Handles web scraping and HTML parsing
- **DatabaseService**: Updates highscore position rankings and provides query methods
- **UserRepository**: Manages database CRUD operations
- **MyDbContext**: Entity Framework Core DbContext with automatic metadata tracking

### Key Design Patterns

- **Dependency Injection**: Autofac container manages service lifetimes
- **Repository Pattern**: `UserRepository` abstracts database operations
- **Service Layer**: Separation of concerns between scraping and database logic
- **Record Types**: `User` model uses C# record for immutability benefits

## Scraping Details

- Scrapes 25 players per page
- Default configuration: pages 1-200 (5,000 total players)
- URL format: `https://secure.runescape.com/m=hiscore_oldschool_hardcore_ironman/overall?page={pageNumber}`
- Death detection via `hiscore-death` CSS class in HTML
- Username extraction from href attributes
- Date parsing format: `dd-MMM-yyyy HH:mm` (e.g., "25-Jan-2025 14:30")

## Update Frequency

The `MyDbContext.ShouldUpdate()` method checks if an update is needed based on the `LastUpdated` timestamp. Updates only occur if 12 or more hours have passed since the last successful update. This feature is currently commented out in `OsrsHighscoreApp.cs`.

## Available Queries

The application supports several query methods:

- `PrintAllUsers()`: Display all tracked players
- `PrintDeadUsers()`: Display all deceased players
- `PrintAliveUsers()`: Display all alive players
- `PrintMostRecentDeaths()`: Display the 500 most recent deaths
- `GetDeadUsersByDateAsync(DateTime date)`: Get players who died on a specific date
- `GetDeadUsersByMonthAsync(int month, int year)`: Get players who died in a specific month

## Dependencies

- **Autofac** (8.0.0): Dependency injection container
- **Microsoft.EntityFrameworkCore.SqlServer** (7.0.14): SQL Server provider
- **Microsoft.EntityFrameworkCore.Tools** (7.0.14): EF Core migrations and design-time tools
- **Microsoft.Extensions.DependencyInjection** (7.0.0): Service provider
- **Microsoft.Graph** (5.52.0): Microsoft Graph API client
- **Microsoft.Graph.Auth** (1.0.0-preview.7): Graph authentication
- **Microsoft.Graph.Core** (3.1.11): Graph core components

## Notes

- The application currently waits for user input before exiting (`Console.In.ReadLineAsync()`)
- The `ShouldUpdate()` check is commented out in the main execution flow
- Death information is extracted from HTML when players have the "hiscore-death" class
- All timestamps are stored in UTC
- The `MetaData.LastUpdated` field is automatically updated on every `SaveChanges()`

## Future Enhancements

- Uncomment and enable the 12-hour update check
- Add command-line arguments for page range configuration
- Implement logging framework
- Add web API or UI for querying data
- Schedule as a Windows Service or Linux daemon
- Add unit tests for scraping and database logic

## License

[Specify your license here]
