namespace Football.Sim;

public class LeagueGenerator : ILeagueGenerator
{
    private Random _random;
    private ITeamBuilder _teamBuilder;
    private ITieBreakerResolver _tieBreakerResolver;
    public LeagueGenerator(
        ITeamBuilder teamBuilder,
        ITieBreakerResolver tieBreakerResolver)
    {
        _random = new Random();
        _teamBuilder = teamBuilder;
        _tieBreakerResolver = tieBreakerResolver;
    }

    private Division CreateDivision(
        string name,
        Guid conferenceId,
        int teamCount,
        List<string> names,
        List<string> cities)
    {
        var division = new Division
        {
            Name = name,
        };
        var teams = new List<Team>();
        var dividedNames = _random.Divide(names, 1, 4);
        var dividedCities = _random.Divide(cities, 1, 4);

        for (var i = 0; i < teamCount; i++)
        {
            teams.Add(_teamBuilder.Build(
                    dividedNames[i][0],
                    dividedCities[i][0],
                    conferenceId,
                    division.Id));
        }
        
        division.Teams = teams;

        return division;
    }
    private Conference CreateConference(
        string name,
        string abreviation,
        List<string> divisionDifferences,
        List<string> teamNames,
        List<string> cities)
    {
        var conference = new Conference
        {
            Name = name,
        };
        
        var dividedTeamNames = _random.Divide(teamNames, 4, 4);
        var dividedCities = _random.Divide(cities.ToList(), 4, 4);
        //var afcConferenceId = 0;
        var divisions = new List<Division>();
        for (var i = 0; i < divisionDifferences.Count ; i++)
        {
            var division = CreateDivision(
                $"{abreviation} {divisionDifferences[i]}",
                conference.Id,
                4,
                dividedTeamNames[i],
                dividedCities[i]);
            divisions.Add(division);
        }

        conference.Divisions = divisions;

        return conference;
    }

    public List<Team> GenerateNewTeams(List<string> names, List<string> cities, int count)
    {
        var teams = new List<Team>();
        for (var i = 0; i < count; i++)
        {
            teams.Add(_teamBuilder.Build(
                names[_random.Next(0, names.Count - 1)],
                cities[_random.Next(0, cities.Count - 1)],
                Guid.Empty,
                Guid.Empty));
        }
        return teams;
    }

    public League Generate(string name, List<string> names, List<string> cities)
    {
        var teamNames = _random.Divide(names, 16, 2);
        var teamCities = _random.Divide(cities, 16, 2);
        var divisionNames = new List<string> { "North", "South", "East", "West" };

        return new League(_tieBreakerResolver)
        {
            Name = name,
            Conferences = new List<Conference>
            {
                CreateConference("American Football Conference", "AFC", divisionNames, teamNames[0], teamCities[0]),
                CreateConference("National Football Conference", "NFC", divisionNames, teamNames[1], teamCities[1])
            }
        };
    }
}