using Microsoft.Extensions.Options;

namespace Football.Sim;

public class GamePlaySimulation : IGamePlaySimulation
{
    private ILeagueGenerator _nflGenerator;
    private ILeagueGenerator _leagueGenerator;
    private IPlayoffGenerator _playoffGenerator;
    private ISeasonGenerator _seasonGenerator;
    private TeamOptions _teamOptions;
    private Random _random => new Random();
    public GamePlaySimulation(
        IOptions<TeamOptions> teamOptions,
        ILeagueGeneratorFactory leagueGeneratorFactory,
        IPlayoffGenerator playoffGenerator,
        ISeasonGenerator seasonGenerator)
    {
        _teamOptions = teamOptions.Value;
        _playoffGenerator = playoffGenerator;
        _seasonGenerator = seasonGenerator;
        _nflGenerator = leagueGeneratorFactory.Get("nfl");
        _leagueGenerator = leagueGeneratorFactory.Get("custom");
    }

    public async Task PlayGameLoopAsync()
    {
        var teamNames = _random.Divide(_teamOptions.Teams.Distinct().ToList(), 32, 2);
        var teamCities = _random.Divide(_teamOptions.Cities.Distinct().ToList(), 32, 2);

        var nfl = _nflGenerator.Generate(
            "National Football League",
            teamNames[1],
            teamCities[1]);
        /**
        var d2League = _leagueGenerator.Generate(
            "D2 Football League",
            teamNames[0],
            teamCities[0]);
        **/
        var stopGame = false;
        //nfl = ChooseTeam(nfl);
        var year = DateOnly.FromDateTime(DateTime.Now).Year;
        while (!stopGame)
        {
            var nflSeason = _seasonGenerator.Generate(year, nfl);
            //var season = _seasonGenerator.Generate(year, d2League);

            foreach (var week in nflSeason.Schedule)
            {
                nflSeason.Play(week.Key);
                //season.Play(week.Key);
            }
            //season.Play();

            _playoffGenerator.Play(year, nfl, nflSeason);
            //_playoffGenerator.Play(year, d2League, season);

            /**
            var promoteTeamsToNfl = new List<Team>
            {
                season.Playoffs.SuperBowl.Home,
                season.Playoffs.SuperBowl.Visitor
            };

            var nflDemotedTeams = nfl.Demote(nflSeason.RegularSeasonGames, 2);
            nfl.Promote(promoteTeamsToNfl);
            d2League.RemoveTeams(promoteTeamsToNfl);
            d2League.Demote(season.RegularSeasonGames, 2);
            nflDemotedTeams.AddRange(
                _leagueGenerator.GenerateNewTeams(
                    _teamOptions.Teams.Distinct().ToList(),
                    _teamOptions.Cities.Distinct().ToList(),
                    2));
            d2League.Promote(nflDemotedTeams);
            **/
            nfl.Reset();
            //d2League.Reset();
            year++;
            //Console.Write("Type 'retire' to retire from the game loop. ");
            //var endingOutput = Console.ReadLine();
            //stopGame = endingOutput?.ToLower() == "retire";
            stopGame = year == 2030;
        }

        await Task.CompletedTask;
    }

    private League ChooseTeam(League league)
    {
        var teams = new List<Team>();
        foreach (var conference in league.Conferences)
        foreach (var division in conference.Divisions)
        foreach (var team in division.Teams)
        {
            Console.WriteLine($"ID: '{team.Id}' {team.City} {team.Name}");
            teams.Add(team);
        }

        while (true)
        {
            Console.WriteLine($"Enter ID to select your team.");
            var teamIdInput = Console.ReadLine();
            if (Guid.TryParse(teamIdInput, out var teamId) && teams.Select(t => t.Id).Contains(teamId))
            {
                var team = teams.Where(t => t.Id == teamId).FirstOrDefault();
                if (team != null && TryValidatePlayerTeam(team.Id, league, out league))
                {
                    return league;
                }
            }
        }
    }

    private bool TryValidatePlayerTeam(Guid teamId, League inLeague, out League league)
    {
        foreach (var conference in inLeague.Conferences)
        foreach (var division in conference.Divisions)
        foreach (var team in division.Teams)
        {
            if (team.Id == teamId)
            {
                team.IsPlayerTeam = true;
                league = inLeague;
                return true;
            }
        }

        league = inLeague;
        return false;
    }
}