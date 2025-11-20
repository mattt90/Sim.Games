using Microsoft.Extensions.Options;
using RandomNameGeneratorLibrary;

namespace Football.Sim;

public class PlayerGenerator : IPlayerGenerator
{
    private Random _random;
    private PersonNameGenerator _personNameGenerator;
    private StatsRandomizerOptions _statsRandomizerOptions;
    public PlayerGenerator(IOptions<StatsRandomizerOptions> statsRandomizerOptions)
    {
        _random = new Random();
        _personNameGenerator = new PersonNameGenerator();
        _statsRandomizerOptions = statsRandomizerOptions.Value;
    }
    public Player Generate(Position position)
    {
        return new Player
        {
            FirstName = _personNameGenerator.GenerateRandomMaleFirstName(),
            //FirstName = Faker.Name.First(),
            LastName = Faker.Name.Last(),
            Position = position,
            Attributes = GenerateAttributes(position)
        };
    }

    public PlayerAttributes GenerateAttributes(Position position)
    {
        var attributes = new PlayerAttributes();
        var propsList = typeof(PlayerAttributes).GetProperties();
        foreach (var property in propsList)
        {
            if (property.CanWrite)
            {
                var v = GetAttributeValue(position, property.Name);
                property.SetValue(attributes, v);
            }
        }

        return attributes;
    }

    private int GetAttributeValue(Position position, string name)
    {
        if (_statsRandomizerOptions.Attributes.ContainsKey(position))
        {
            var gradeClasses = _statsRandomizerOptions.Attributes[position];
            if (gradeClasses.ContainsKey(name))
            {
                var gradeClass = gradeClasses[name];
                if (_statsRandomizerOptions.Stats.ContainsKey(gradeClass))
                {
                    var grades = _statsRandomizerOptions.Stats[gradeClass];
                    var pick = _random.Pick(new Dictionary<Grade, double> 
                    { 
                        { Grade.S, 0.1 },
                        { Grade.A, 0.1 },
                        { Grade.B, 15.0 },
                        { Grade.C, 5.0 },
                        { Grade.D, 0.1 },
                        { Grade.F, 0.1 }, 
                    });

                    if (grades.ContainsKey(pick))
                    {
                        var grade = grades[pick];
                        return _random.Next(grade.Min, grade.Max);
                    }
                }
            }
        } 

        return _random.Next(0, 99);
    }
}