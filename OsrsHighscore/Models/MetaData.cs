using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsrsHighscore.Models;

public record MetaData
{
    public int Id { get; set; }
    public DateTime LastUpdated { get; set; }

}
