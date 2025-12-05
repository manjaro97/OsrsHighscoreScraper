using Microsoft.EntityFrameworkCore;
using OsrsHighscore.Models;

namespace OsrsHighscore;

public class MyDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<MetaData> MetaData { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string connectionString = "Server=localhost\\MSSQLSERVER01;Database=OsrsHighscore;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;";

        optionsBuilder.UseSqlServer(connectionString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed the Metadata table with an initial row
        modelBuilder.Entity<MetaData>().HasData(
            new MetaData { Id = 1, LastUpdated = DateTime.UtcNow }
        );
    }

    public override int SaveChanges()
    {
        UpdateLastUpdated();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateLastUpdated();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void UpdateLastUpdated()
    {
        var metadata = MetaData.FirstOrDefault(m => m.Id == 1);
        if (metadata != null)
        {
            metadata.LastUpdated = DateTime.UtcNow;
            MetaData.Update(metadata);
        }
    }

    public bool ShouldUpdate()
    {
        var metadata = MetaData.FirstOrDefault(m => m.Id == 1);
        if (metadata != null)
        {
            return (DateTime.UtcNow - metadata.LastUpdated).TotalHours > 12;
        }
        return false; // If no metadata found, assume it hasn't been updated recently
    }
}