using Sim.Games.Data;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Sim.Games.Data.Models;

[Index(nameof(Name), IsUnique = true)]
public class League : BaseModel<League>
{    
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    public int DivisionCount { get; set; }
    public int ConferenceCount { get; set; }
    public SportType Type { get; set; }

    public override void Map(League body)
    {
        base.Map(body);

        Name = body.Name;
        DivisionCount = body.DivisionCount;
        ConferenceCount = body.ConferenceCount;
        Type = body.Type;
    }
}
