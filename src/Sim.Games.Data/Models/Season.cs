using Sim.Games.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Sim.Games.Data.Models;

public class Season : BaseModel<Season>
{
    public int Year { get; set; }

    [ForeignKey(nameof(League)), Required]
    public int LeagueId { get; set; }

    public override void Map(Season body)
    {
        base.Map(body);

        Year = body.Year;
        LeagueId = body.LeagueId;
    }
}
