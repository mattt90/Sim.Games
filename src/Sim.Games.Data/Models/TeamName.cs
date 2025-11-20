using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Sim.Games.Data.Models;

[Index(nameof(Name), IsUnique = true)]
public class TeamName : BaseModel<TeamName>
{    
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public override void Map(TeamName body)
    {
        base.Map(body);

        Name = body.Name;
    }
}
