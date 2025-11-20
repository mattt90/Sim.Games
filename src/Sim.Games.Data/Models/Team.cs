using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Sim.Games.Data.Models;

public class Team : BaseModel<Team>
{
    public virtual TeamName TeamName { get; set; } = null!;
    [ForeignKey(nameof(TeamName)), Required]
    public int TeamNameId { get; set; }
    [ForeignKey(nameof(Location)), Required]
    public int LocationId { get; set; }
    public virtual Location Location { get; set; } = null!;
    [ForeignKey(nameof(Division)), Required]
    public int DivisionId { get; set; }
    public virtual Division Division { get; set; } = null!;
    public int PreviousSeasonRank { get; set; }
    public override void Map(Team body)
    {
        base.Map(body);

        TeamNameId = body.TeamNameId;
        LocationId = body.LocationId;
        DivisionId = body.DivisionId;
        PreviousSeasonRank = body.PreviousSeasonRank;
    }
}
