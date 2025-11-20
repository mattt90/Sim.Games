namespace Football.Sim;

public class League
{
    private ITieBreakerResolver _tieBreakerResolver;
    public League(ITieBreakerResolver tieBreakerResolver)
    {
        _tieBreakerResolver = tieBreakerResolver;
    }
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public List<Conference> Conferences = new();

    public void RemoveTeams(List<Team> teamsToRemove)
    {
        var replacedTeamsCount = 0;
        foreach (var conference in Conferences)
        {
            foreach (var division in conference.Divisions)
            {
                var rTeams = new List<Team>();
                foreach (var team in division.Teams)
                {
                    if (teamsToRemove.Select(t => t.Id).Contains(team.Id))
                    {
                        rTeams.Add(team);
                        //division.Teams.Remove(team);
                        replacedTeamsCount++;
                    }
                }

                foreach (var t in rTeams)
                {
                    division.Teams.Remove(t);
                }

                if (replacedTeamsCount == teamsToRemove.Count)
                {
                    return;
                }
            }
        }
    }

    public void Promote(List<Team> promoteTeams)
    {
        var promotedTeamCount = 0;
        foreach (var conference in Conferences)
        {
            foreach (var division in conference.Divisions)
            {
                while (division.Teams.Count != division.TeamCount)
                {
                    var team = promoteTeams[promotedTeamCount];
                    team.ConferenceId = conference.Id;
                    team.DivisionId = division.Id;
                    division.Teams.Add(team);
                    promotedTeamCount++;
                }
                
                if (promotedTeamCount == promoteTeams.Count)
                {
                    return;
                }
            }
        }
    }

    // maybe combine with reset
    public List<Team> Demote(List<Game> seasonGames, int demoteCount)
    {
        var teams = new List<Team>();
        foreach (var conference in Conferences)
        {
            foreach (var division in conference.Divisions)
            {
                teams.AddRange(division.Teams);
            }
        }

        var rankedTeams = _tieBreakerResolver.BreakTie(teams, seasonGames);
        var demotedTeams = new List<Team>();

        for (var i = 0; i < demoteCount;)
        {
            demotedTeams.Add(rankedTeams[rankedTeams.Count - ++i]);
        }

        var replacedTeamsCount = 0;
        foreach (var conference in Conferences)
        {
            foreach (var division in conference.Divisions)
            {
                var teamsToRemove = new List<Team>();
                foreach (var team in division.Teams)
                {
                    if (demotedTeams.Select(t => t.Id).Contains(team.Id))
                    {
                        teamsToRemove.Add(team);
                        //division.Teams.Remove(team);
                        replacedTeamsCount++;
                    }
                }

                if (teamsToRemove.Count > 0)
                {
                    foreach (var team in teamsToRemove)
                    {
                        division.Teams.Remove(team);
                    }

                    if (replacedTeamsCount == demoteCount)
                    {
                        PrintDemotedTeams(demotedTeams);
                        return demotedTeams;
                    }
                }
            }
        }

        PrintDemotedTeams(demotedTeams);
        return demotedTeams;
    }

    private void PrintDemotedTeams(List<Team> teams)
    {
        Console.WriteLine($"Teams demoted: {string.Join(", ", teams.Select(t => $"{t.City} {t.Name}"))}");
    }

    public void Reset()
    {
        foreach (var conference in Conferences)
        {
            foreach (var division in conference.Divisions)
            {
                foreach (var team in division.Teams)
                {
                    team.Reset();
                    team.DivisionId = division.Id;
                    team.ConferenceId = conference.Id;
                }
            }
        }
    }

    public void PrintStandings()
    {
        Console.WriteLine($"\n{Name} End of Season Standings");

        foreach (var conference in Conferences)
        {
            Console.WriteLine($"{conference.Name}\n");
            foreach (var division in conference.Divisions)
            {
                Console.WriteLine($"{division.Name}\n");
                foreach (var team in division.Teams)
                {
                    if (team.IsPlayerTeam)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"{team.City} {team.Name}: {team.Wins}-{team.Losses}-{team.Ties}");
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    else
                    {
                        Console.WriteLine($"{team.City} {team.Name}: {team.Wins}-{team.Losses}-{team.Ties}");
                    }
                }
            }
        }
    }
}