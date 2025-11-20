using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Sim.Games.Data.Models;

[Index(nameof(Name), IsUnique = true)]
public class Division : BaseModel<Division>
{    
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public Conference Conference { get; set; } = null!;
    [ForeignKey(nameof(Conference)), Required]
    public int ConferenceId { get; set; }

    public override void Map(Division body)
    {
        base.Map(body);

        Name = body.Name;
        ConferenceId = body.ConferenceId;
    }
}
