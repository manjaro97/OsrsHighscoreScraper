using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsrsHighscore.Models;

public record User
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Id { get; set; }
    public string? Name { get; set; }
    public bool IsAlive { get; set; }
    public int? AliveHighscorePos { get; set; }
    public int? DeathHighscorePos { get; set; }
    public DateTime? DeathDate { get; set; }
    public string? TotalLevel { get; set; }
    public string? TotalXp { get; set; }

    public override string ToString()
    {
        if (IsAlive)
        {
            return $"AlivePos:{AliveHighscorePos,-5}\t{Name,-16}\tTotalPos: {Id,-5}\tTotal level: {TotalLevel,-4}";
        }
        else
        {
            return $"DeathPos:{DeathHighscorePos,-5}\t{Name,-16}\tTotalPos: {Id,-5}\tDied at level: {TotalLevel,-4}\tDate: {DeathDate}";
        }
    }
}

