using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Sim.Games.Data.Models;

[Index(nameof(Name), IsUnique = true)]
public class Location : BaseModel<Location>
{    
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public override void Map(Location body)
    {
        base.Map(body);

        Name = body.Name;
    }
}
