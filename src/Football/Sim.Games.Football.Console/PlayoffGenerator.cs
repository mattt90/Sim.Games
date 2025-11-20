namespace Football.Sim;

public class PlayoffGenerator : IPlayoffGenerator
{
    private ITieBreakerResolver _tieBreakerResolver;
    private Random _random;
    public PlayoffGenerator(ITieBreakerResolver tieBreakerResolver)
    {
        _tieBreakerResolver = tieBreakerResolver;
        _random = new Random();
    }
    public void Play(int year, League league, Season season)
    {
        var playoffs = Generate(year, league, season.RegularSeasonGames);
        league.PrintStandings();

        PlayWildCardRound(playoffs);
        PlayDivisionCardRound(playoffs);
        PlayConferenceChampionGames(playoffs);
        Console.Write("\nBig Game\n");
        playoffs.SuperBowl.Play(true);
        playoffs.SuperBowl.Print();
        
        if (playoffs.SuperBowl.Victor!.IsPlayerTeam)
        {
            Console.ForegroundColor = ConsoleColor.Green;
        }
        Console.WriteLine($"\nBIG GAME {year} Winners {playoffs.SuperBowl.Victor!.City} {playoffs.SuperBowl.Victor.Name}!!\n");
        Console.ForegroundColor = ConsoleColor.White;

        season.Playoffs = playoffs;
    }

    public Playoffs Generate(int year, League league, List<Game> games)
    {
        var seeds = CalculateConferenceSeeds(league, games);
        var wildcardGames = CalculateWildcardGames(seeds);
        return new Playoffs 
        {
            Id = year,
            Year = year,
            Seeds = seeds,
            WildCardGames = wildcardGames
        };
    }
    
    public List<Game> PlayConferenceChampionGames(Playoffs playoffs)
    {
        Console.WriteLine("\nConference Champion Playoffs\n");
        foreach (var game in playoffs.ConferenceGames)
        {
            game.Play(true);
            game.Print();
        }

        playoffs.SuperBowl = CalculateSuperBowlGame(playoffs);
        return playoffs.ConferenceGames;
    }

    private Game CalculateSuperBowlGame(Playoffs playoffs)
    {
        var teams = new List<Team>();
        foreach (var seeds in playoffs.Seeds)
        {
            teams.Add(GetPlayoffRoundTeam(playoffs.ConferenceGames, seeds));
        }

        teams = teams.OrderByDescending(t => t.RecordCount).ToList();

        var game = new Game
        {
            Home = teams[0],
            Visitor = teams[1]
        };

        playoffs.SuperBowl = game;

        return game;
    }

    private Team GetPlayoffRoundTeam(List<Game> games, ConferencePlayoffSeeds seeds, bool seedOneBye = false)
    {
        var teams = new List<Team>();

        if (seedOneBye)
        {
            teams.Add(seeds.OneSeed);
        }
        else
        {
            teams = CheckTeamAvailability(games, seeds.OneSeed, teams);
        }

        teams = CheckTeamAvailability(games, seeds.TwoSeed, teams);
        teams = CheckTeamAvailability(games, seeds.ThreeSeed, teams);
        teams = CheckTeamAvailability(games, seeds.FourSeed, teams);
        teams = CheckTeamAvailability(games, seeds.FiveSeed, teams);
        teams = CheckTeamAvailability(games, seeds.SixSeed, teams);
        teams = CheckTeamAvailability(games, seeds.SevenSeed, teams);
        // TODO: Can short this??

        return teams.First();
    }

    public List<Game> PlayDivisionCardRound(Playoffs playoffs)
    {
        Console.WriteLine("\nDivision Playoff games\n");
        foreach (var game in playoffs.DivisionGames)
        {
            game.Play(true);
            game.Print();
        }

        CalculateConferenceChampionGames(playoffs);
        return playoffs.DivisionGames;
    }

    private void CalculateConferenceChampionGames(Playoffs playoffs)
    {
        playoffs.ConferenceGames = new List<Game>();
        foreach (var seeds in playoffs.Seeds)
        {
            playoffs.ConferenceGames.AddRange(GetPlayoffRoundGames(playoffs.DivisionGames, seeds));
        }
    }

    public List<Game> PlayWildCardRound(Playoffs playoffs)
    {
        Console.WriteLine($"\nWildcard Round\n");
        foreach (var game in playoffs.WildCardGames)
        {
            game.Play(true);
            game.Print();
        }

        CalculateDivisionGames(playoffs);

        return playoffs.WildCardGames;
    }

    private void CalculateDivisionGames(Playoffs playoffs)
    {
        playoffs.DivisionGames = new List<Game>();
        foreach (var seeds in playoffs.Seeds)
        {
            playoffs.DivisionGames.AddRange(GetPlayoffRoundGames(playoffs.WildCardGames, seeds, true));
        }
    }

    private List<Game> GetPlayoffRoundGames(List<Game> games, ConferencePlayoffSeeds seeds, bool seedOneBye = false)
    {
        var teams = new List<Team>();
        var returnGames = new List<Game>();
        if (seedOneBye)
        {
            teams.Add(seeds.OneSeed);
        }
        else
        {
            teams = CheckTeamAvailability(games, seeds.OneSeed, teams);
        }

        teams = CheckTeamAvailability(games, seeds.TwoSeed, teams);
        teams = CheckTeamAvailability(games, seeds.ThreeSeed, teams);
        teams = CheckTeamAvailability(games, seeds.FourSeed, teams);
        teams = CheckTeamAvailability(games, seeds.FiveSeed, teams);
        teams = CheckTeamAvailability(games, seeds.SixSeed, teams);
        teams = CheckTeamAvailability(games, seeds.SevenSeed, teams);

        for (var i = 0; i < teams.Count / 2; i++)
        {
            returnGames.Add(new Game
            {
                // Id = TODO: add
                Home = teams[i],
                Visitor = teams[teams.Count - 1 - i]
            });
        }

        return returnGames;
    }

    private List<Team> CheckTeamAvailability(List<Game> games, Team team, List<Team> teams)
    {
        if (IsTeamStillAlive(games, team))
        {
            teams.Add(team);
        }

        return teams;
    }
    private bool IsTeamStillAlive(List<Game> games, Team team)
    {
        return games.Any(g => g.Victor!.Id == team.Id);
    }

    private List<Game> CalculateWildcardGames(List<ConferencePlayoffSeeds> conferenceSeeds)
    {
        var games = new List<Game>();
        foreach (var seeds in conferenceSeeds)
        {
            games.Add(new Game
            {
                Home = seeds.TwoSeed,
                Visitor = seeds.SevenSeed
            });
            games.Add(new Game
            {
                Home = seeds.ThreeSeed,
                Visitor = seeds.SixSeed
            });
            games.Add(new Game
            {
                Home = seeds.FourSeed,
                Visitor = seeds.FiveSeed
            });
        }

        return games;
    }

    private List<ConferencePlayoffSeeds> CalculateConferenceSeeds(League league, List<Game> games)
    {
        var seeds = new List<ConferencePlayoffSeeds>();

        foreach (var conference in league.Conferences)
        {
            seeds.Add(CalculateConferenceSeeds(conference, games));
        }

        return seeds;
    }

    private ConferencePlayoffSeeds CalculateConferenceSeeds(Conference conference, List<Game> games)
    {
        var seeds = new ConferencePlayoffSeeds();
        var divisionLeaders = new List<Team>();
        var divisionTeams = new List<Team>();
        foreach (var division in conference.Divisions)
        {
            var leader = FindDivisionLeader(division, games);
            divisionLeaders.Add(leader);
            foreach (var team in division.Teams)
            {
                if (team.Id != leader.Id)
                {
                    divisionTeams.Add(team);
                }
            }
        }

        var top4 = _tieBreakerResolver.BreakTie(divisionLeaders, games);
        seeds.OneSeed = top4[0];
        seeds.TwoSeed = top4[1];
        seeds.ThreeSeed = top4[2];
        seeds.FourSeed = top4[3];

        var wildcard = _tieBreakerResolver.BreakTie(divisionTeams, games);
        seeds.FiveSeed = wildcard[0];
        seeds.SixSeed = wildcard[1];
        seeds.SevenSeed = wildcard[2];

        seeds.Print();

        return seeds;
    }

    private Team FindDivisionLeader(Division division, List<Game> games)
    {
        division.Teams = _tieBreakerResolver.BreakTie(division.Teams, games);
        return division.Teams.First();
    }
}