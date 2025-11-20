using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using RandomNameGeneratorLibrary;

namespace Sim.Games.Data.Models;

public class Player : BaseModel<Player>
{    
    [Required, MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;
    [Required, MaxLength(100)]
    public string LastName { get; set; } = string.Empty;
    public int Height { get; set; }
    public int Weight { get; set; }
    public DateOnly BirthDay { get; set; }

    [ForeignKey(nameof(Team)), Required]
    public int TeamId { get; set; }
    public virtual Team Team { get; set; } = null!;

    public Player()
    {
        var random = new Random();
        var personNameGenerator = new PersonNameGenerator();
        FirstName = personNameGenerator.GenerateRandomMaleFirstName();
        LastName = Faker.Name.Last(); // TODO: do better and add more properties
    }

    public override void Map(Player body)
    {
        base.Map(body);

        FirstName = body.FirstName;
        LastName = body.LastName;
        Height = body.Height;
        Weight = body.Weight;
        BirthDay = body.BirthDay;
    }
}
