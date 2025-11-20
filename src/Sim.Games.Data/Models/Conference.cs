using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Sim.Games.Data.Models;

[Index(nameof(Name), IsUnique = true)]
public class Conference : BaseModel<Conference>
{    
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public League League { get; set; } = null!;
    [ForeignKey(nameof(League)), Required]
    public int LeagueId { get; set; }

    public override void Map(Conference body)
    {
        base.Map(body);

        Name = body.Name;
        LeagueId = body.LeagueId;
    }
}
