namespace Football.Sim;

public class TieBreakerResolver : ITieBreakerResolver
{
    private Random _random = new Random();
    private Team TeamBreakTie(List<Team> teams, List<Game> games)
    {
        return TieBreakerChain(
                new List<Func<List<Team>, List<Game>, Team?>>
                {
                    BestRecord,
                    HeadToHead,
                    BestWonLossTieDivisionGames,
                    BestWonLossTieCommonGames,
                    BestWonLossTieConferenceGames,
                    StrengthOfVictory,
                    StrengthOfSchedule,
                    RankPointsAmongConferenceTeams,
                    RankPointsAmongAllTeams,
                    BestNetPointsCommonGames,
                    BestNetPointsAllGames,
                    BestNetTouchdownsAllGames,
                },
                CoinFlip,
                teams,
                games
            );
    }

    public List<Team> BreakTie(List<Team> teams, List<Game> games)
    {
        var finalTeams = new List<Team>();
        
        while (teams.Count != 0)
        {
            if (teams.Count == 1)
            {
                finalTeams.Add(teams.First());
                teams = new List<Team>();
                continue;
            }
            var team = TeamBreakTie(
                teams,
                games);
            finalTeams.Add(team);
            teams = teams.Where(t => t.Id != team.Id).ToList();
        }
        
        return finalTeams;
    }

    private Team TieBreakerChain(
        List<Func<List<Team>, List<Game>, Team?>> functions,
        Func<List<Team>, List<Game>, Team> finalFunction,
        List<Team> teams,
        List<Game> games)
    {
        foreach (var function in functions)
        {
            var methodName = function.Method.Name;
            if (teams.Count == 0)
            {
                Console.WriteLine("Functions teams is 0");
            }

            var team = function(teams, games);
            if (team != null)
            {
                //Console.WriteLine($"Tie broke via {methodName}");
                return team;
            }
        }

        if (teams.Count == 0)
        {
            Console.WriteLine("TieBreaker teams is 0");
        }
        
        return finalFunction(teams, games);
    }

    private Team? BestRecord(List<Team> teams, List<Game> games)
    {
        var records = teams.ToDictionary(t => t.Id, t => t.RecordCount);

        // TODO: this pattern seems to repeat
        var orderedValues = records.Values.OrderDescending().ToList();
        var highestCounts = records.Where(s => s.Value == orderedValues.First()).ToList();

        if (highestCounts.Count == teams.Count)
        {
            return null;
        }

        if (highestCounts.Count == 1)
        {
            return teams.First(t => t.Id == highestCounts.First().Key);
        }

        var selectedTeams = teams.Where(t => highestCounts.Select(s => s.Key).Contains(t.Id)).ToList();
        if (selectedTeams.Count == 0)
        {
            Console.WriteLine("Selected counts is 0");
        }
        return TeamBreakTie(
            selectedTeams,
            games);
    }

    private Team? FindBestWonLossTieRecord(List<Team> teams, List<Game> filteredGames)
    {
        if (filteredGames == null || filteredGames.Count == 0)
        {
            return null;
        }

        var count = new Dictionary<Guid, double>();

        foreach (var team in teams)
        {
            var games = filteredGames.Where(g => g.Home.Id == team.Id || g.Visitor.Id == team.Id).ToList();
            foreach (var game in games)
            {
                // TODO: not sure if game.Victor.Id == game.Home.Id
                //if (game.Victor != null && game.Victor.Id == game.Home.Id)
                if (game.Victor != null && game.Victor.Id == team.Id)
                {
                    if (count.ContainsKey(game.Victor.Id))
                    {
                        count[game.Victor.Id] = count[game.Victor.Id] + 1;
                    }
                    else
                    {
                        count[game.Victor.Id] = 1;
                    }
                }
                if (game.Victor != null && game.Victor.Id != team.Id)
                {
                    // Loss do nothing
                }
                // Draw
                else
                {
                    if (game.Home.Id == team.Id || game.Visitor.Id == team.Id)
                    {
                        // TODO: duplicate code
                        if (count.ContainsKey(team.Id))
                        {
                            count[team.Id] = count[team.Id] + 0.5;
                        }
                        else
                        {
                            count[team.Id] = 0.5;
                        }
                    }
                }
            }
        }

        var orderedCounts = count.Values.OrderDescending();
        var highestCounts = count.Where(c => c.Value == orderedCounts.First()).ToList();

        if (highestCounts.Count == teams.Count)
        {
            return null;
        }

        if (highestCounts.Count == 1)
        {
            return teams.First(t => t.Id == count.First(c => c.Value == highestCounts.Select(c => c.Value).First()).Key);
        }

        return TeamBreakTie(
            teams
                .Where(t => highestCounts.Select(c => c.Key).Contains(t.Id))
                .ToList(),
            filteredGames);
    }

    private Team? BestWonLossTieDivisionGames(List<Team> teams, List<Game> games)
    {
        var teamIds = teams.Select(t => t.Id).ToList();
        var filteredGames = games
            .Where(g => g.IsDivisionalGame && (teamIds.Contains(g.Home.Id) || teamIds.Contains(g.Visitor.Id)))
            .ToList();
        
        return FindBestWonLossTieRecord(teams, filteredGames);
    }

    private List<Game> FindCommonGames(List<Team> teams, List<Game> games)
    {
        if (teams.Count == 0)
        {
            return new List<Game>();
        }

        var commonGames = games
            .Where(g => teams.Select(t => t.Id).Contains(g.Home.Id) || 
                teams.Select(t => t.Id).Contains(g.Visitor.Id))
            .ToList();

        var commonOppentDictionary = new Dictionary<Guid, List<Guid>>();
        foreach (var team in teams)
        {
            var oIds = commonGames.Where(g => g.Home.Id == team.Id).Select(g => g.Visitor.Id).ToList();
            oIds.AddRange(commonGames.Where(g => g.Visitor.Id == team.Id).Select(g => g.Home.Id).ToList());
            commonOppentDictionary.Add(team.Id, oIds.Distinct().ToList());
        }

        var finalOpponentIds = commonOppentDictionary.Values.First();
        foreach (var teamIds in commonOppentDictionary.Values)
        {
            finalOpponentIds = finalOpponentIds.Intersect(teamIds).ToList();
        }

        return commonGames
            .Where(g => (finalOpponentIds.Contains(g.Home.Id) && teams.Select(t => t.Id).Contains(g.Visitor.Id)) ||
                (finalOpponentIds.Contains(g.Visitor.Id) && teams.Select(t => t.Id).Contains(g.Home.Id)))
            .ToList();
    }

    private Team? BestWonLossTieCommonGames(List<Team> teams, List<Game> games)
    {
        var filteredGames = FindCommonGames(teams, games);

        return FindBestWonLossTieRecord(teams, filteredGames);
    }
    private Team? BestWonLossTieConferenceGames(List<Team> teams, List<Game> games)
    {
        var teamIds = teams.Select(t => t.Id).ToList();
        var filteredGames = games
            .Where(g => g.IsConferenceGame && (teamIds.Contains(g.Home.Id) || teamIds.Contains(g.Visitor.Id)))
            .ToList();
        
        return FindBestWonLossTieRecord(teams, filteredGames);
    }

    private double FindStrengthOfTeams(List<Guid> teamIds, List<Game> games)
    {
        var strength = 0.0;
        foreach (var game in games)
        {
            if (game.Victor == null)
            {
                if (teamIds.Contains(game.Home.Id) ||
                    teamIds.Contains(game.Visitor.Id))
                {
                    strength = strength + 0.5;
                }
                continue;
            }
            
            if (teamIds.Contains(game.Victor.Id))
            {
                strength = strength + 1;
            }
        }

        return strength;
    }

    private Team? StrengthOfVictory(List<Team> teams, List<Game> games)
    {
        var strengths = new Dictionary<Guid, double>();

        foreach (var team in teams)
        {
            var victoryGames = games.Where(g => g.Victor?.Id == team.Id).ToList();
            var opponents = victoryGames.Where(g => g.Home.Id != team.Id).Select(g => g.Home.Id).ToList();
            opponents.AddRange(victoryGames.Where(g => g.Visitor.Id != team.Id).Select(g => g.Visitor.Id).ToList());
            strengths.Add(team.Id, FindStrengthOfTeams(opponents, games));
        }

        // TODO: this pattern seems to repeat
        var orderedValues = strengths.Values.OrderDescending().ToList();
        var highestCounts = strengths.Where(s => s.Value == orderedValues.First()).ToList();

        if (highestCounts.Count == teams.Count)
        {
            return null;
        }

        if (highestCounts.Count == 1)
        {
            return teams.First(t => t.Id == highestCounts.First().Key);
        }

        return TeamBreakTie(
            teams.Where(t => highestCounts.Select(s => s.Key).Contains(t.Id)).ToList(),
            games);
    }
    private Team? StrengthOfSchedule(List<Team> teams, List<Game> games)
    {
        var strengths = new Dictionary<Guid, double>();

        // TODO: duplicated code
        foreach (var team in teams)
        {
            var teamGames = games.Where(g => g.Home.Id == team.Id || g.Visitor.Id == team.Id).ToList();
            var opponents = teamGames.Where(g => g.Home.Id != team.Id).Select(g => g.Home.Id).ToList();
            opponents.AddRange(teamGames.Where(g => g.Visitor.Id != team.Id).Select(g => g.Visitor.Id).ToList());
            strengths.Add(team.Id, FindStrengthOfTeams(opponents, games));
        }

        // TODO: this pattern seems to repeat
        var orderedValues = strengths.Values.OrderDescending().ToList();
        var highestCounts = strengths.Where(s => s.Value == orderedValues.First()).ToList();

        if (highestCounts.Count == teams.Count)
        {
            return null;
        }

        if (highestCounts.Count == 1)
        {
            return teams.First(t => t.Id == highestCounts.First().Key);
        }

        var selectedTeams = teams.Where(t => highestCounts.Select(s => s.Key).Contains(t.Id)).ToList();
        if (selectedTeams.Count == 0)
        {
            Console.WriteLine("Teams is 0");
        }
        return TeamBreakTie(
            selectedTeams,
            games);
    }

    private Team? RankPointsAmongConferenceTeams(List<Team> teams, List<Game> games)
    {
        // TODO: pass List<Team>
        var allTeams = games.Select(g => g.Home).Distinct().ToList();

        var rankLookup = new Dictionary<Guid, int>();

        foreach (var team in teams)
        {
            // TODO: don't need to run this query everytime
            var conferenceTeams = allTeams.Where(t => t.ConferenceId == team.ConferenceId).ToList();
            var pointsScored = conferenceTeams.OrderByDescending(t => t.PointsScored).ToList();
            var pointsAllowed = conferenceTeams.OrderBy(t => t.PointsAllowed).ToList();
            // TODO: Tie breakers in this
            var score = pointsScored.FindIndex(s => s.Id == team.Id) + pointsAllowed.FindIndex(s => s.Id == team.Id);
            rankLookup.Add(team.Id, score);
        }

        var orderedScores = rankLookup.Values.Order();
        var highestScores = rankLookup.Where(p => p.Value == orderedScores.First()).ToList();
        if (highestScores.Count == teams.Count)
        {
            return null;
        }

        if (highestScores.Count == 1)
        {
            return teams.First(t => t.Id == highestScores.Select(s => s.Key).First());
        }

        var selectedTeams = teams.Where(t => highestScores.Select(s => s.Key).Contains(t.Id)).ToList();
        if (selectedTeams.Count() == 0)
        {
            Console.WriteLine("Teams count is 0");
        }
        return TeamBreakTie(
            selectedTeams,
            games);
    }
    private Team? RankPointsAmongAllTeams(List<Team> teams, List<Game> games)
    {
        var rankLookup = new Dictionary<Guid, int>();

        foreach (var team in teams)
        {
            // TODO: don't need to run this query everytime
            var pointsScored = teams.OrderByDescending(t => t.PointsScored).ToList();
            var pointsAllowed = teams.OrderBy(t => t.PointsAllowed).ToList();
            // TODO: Tie breakers in this
            var score = pointsScored.FindIndex(s => s.Id == team.Id) + pointsAllowed.FindIndex(s => s.Id == team.Id);
            rankLookup.Add(team.Id, score);
        }

        var orderedScores = rankLookup.Values.Order();
        var highestScores = rankLookup.Where(p => p.Value == orderedScores.First()).ToList();
        if (highestScores.Count == teams.Count)
        {
            return null;
        }

        if (highestScores.Count == 1)
        {
            return teams.First(t => t.Id == highestScores.Select(s => s.Key).First());
        }

        var selectedTeams = teams.Where(t => highestScores.Select(s => s.Key).Contains(t.Id)).ToList();
        if (selectedTeams.Count() == 0)
        {
            Console.WriteLine("Team count is 0");
        }
        return TeamBreakTie(
            selectedTeams,
            games);
    }

    private Team? FindNetPoints(List<Team> teams, List<Game> games)
    {
        var netPointsDictionary = new Dictionary<Guid, int>();
        foreach (var team in teams)
        {
            var teamGames = games.Where(g => g.Home.Id == team.Id || g.Visitor.Id == team.Id).ToList();
            var score = teamGames.Select(g => (g.Home.Id == team.Id ? g.HomeScore : g.VisitorScore) - (g.Home.Id == team.Id ? g.VisitorScore : g.HomeScore)).Sum();
            netPointsDictionary.Add(team.Id, score);
        }

        var orderedScores = netPointsDictionary.Values.OrderDescending();
        var highestScores = netPointsDictionary.Where(p => p.Value == orderedScores.First()).ToList();
        if (highestScores.Count == teams.Count)
        {
            return null;
        }

        if (highestScores.Count == 1)
        {
            return teams.First(t => t.Id == highestScores.Select(s => s.Key).First());
        }

        var selectedTeams = teams.Where(t => highestScores.Select(s => s.Key).Contains(t.Id)).ToList();
        if (selectedTeams.Count() == 0)
        {
            Console.WriteLine("Teams is 0");
        }
        return TeamBreakTie(
            selectedTeams,
            games);
    }
    private Team? BestNetPointsCommonGames(List<Team> teams, List<Game> games)
    {
        var commonGames = FindCommonGames(teams, games);
        return FindNetPoints(teams, commonGames);
    }
    private Team? BestNetPointsAllGames(List<Team> teams, List<Game> games)
    {
        return FindNetPoints(teams, games);
    }
    private Team? BestNetTouchdownsAllGames(List<Team> teams, List<Game> games)
    {
        var orderedTeams = teams.OrderByDescending(t => t.TouchdownCount).ToList();
        var teamsWithHighest = teams.Where(t => t.TouchdownCount == orderedTeams.First().TouchdownCount).ToList();
        if (teamsWithHighest.Count() == teams.Count)
        {
            return null;
        }

        if (teamsWithHighest.Count() == 1)
        {
            return teamsWithHighest.First();
        }

        if (teamsWithHighest.Count() == 0)
        {
            Console.WriteLine("Team count is 0");
        }

        return TeamBreakTie(
            teamsWithHighest,
            games);
    }

    private Team CoinFlip(List<Team> teams, List<Game> games)
    {
        return teams[_random.Next(0, teams.Count - 1)];
    }

    private Team? HeadToHead(List<Team> teams, List<Game> games)
    {
        // TODO: could remove this query
        var filteredGames = games
            .Where(g => teams.Select(t => t.Id).Contains(g.Home.Id) && 
                teams.Select(t => t.Id).Contains(g.Visitor.Id))
            .ToList();

        if (filteredGames == null || filteredGames.Count == 0)
        {
            return null;
        }

        // TODO: This can be refactored
        var count = new Dictionary<Guid, double>();
        foreach (var game in filteredGames)
        {
            if (game.Victor == null)
            {
                if (count.ContainsKey(game.Home.Id))
                {
                    count[game.Home.Id] = count[game.Home.Id] = count[game.Home.Id] = count[game.Home.Id] + 0.5;
                }
                else
                {
                    count[game.Home.Id] = 0.5;
                }
                if (count.ContainsKey(game.Visitor.Id))
                {
                    count[game.Visitor.Id] = count[game.Visitor.Id] = count[game.Visitor.Id] = count[game.Visitor.Id] + 0.5;
                }
                else
                {
                    count[game.Visitor.Id] = 0.5;
                }
            }
            else
            {
                if (count.ContainsKey(game.Victor.Id))
                {
                    count[game.Victor.Id] = count[game.Victor.Id]++;
                }
                else
                {
                    count[game.Victor.Id] = 1;
                }
            }
        }

        if (count.Keys.Count == 0)
        {
            return null;
        }

        if (count.Keys.Count == 1)
        {
            return teams.First(t => t.Id == count.Keys.First());
        }

        var orderedCount = count.Values.OrderDescending().ToList();
        var topCounts = count.Where(c => c.Value == orderedCount.First()).ToList();
        if (topCounts.Count == teams.Count)
        {
            return null;
        }
        if (topCounts.Count == 1)
        {
            return teams.First(t => t.Id == topCounts.Select(c => c.Key).First());
        }

        if (teams.Count == 0)
        {
            Console.WriteLine("Teams Count is 0");
        }

        return TeamBreakTie(
                teams
                    .Where(t => topCounts.Select(c => c.Key).Contains(t.Id))
                    .ToList(),
                games);
    }
}