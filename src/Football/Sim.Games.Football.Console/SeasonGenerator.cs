namespace Football.Sim;

public class SeasonGenerator : ISeasonGenerator
{
    private Random _random;
    private List<int> _byeWeeks;
    public SeasonGenerator()
    {
        _random = new Random();
        _byeWeeks = new List<int> { 5, 6, 7, 8, 9, 10, 11, 12 };
    }

    public Season Generate(int year, League league)
    {
        var games = PrepareSchedule(year, league);
        // TODO: work in byes
        var schedule = ScheduleGames(games);
        return new Season 
        {
            Id = year,
            Year = year,
            RegularSeasonGames = games,
            Schedule = schedule.OrderBy(s => s.Key).ToDictionary(s => s.Key, s => s.Value)
        };
    }

    private Dictionary<int, List<Game>> ScheduleGames(List<Game> games)
    {
        //var schedule = new Dictionary<int, List<Game>>();
        var gameCount = games.Count();
        var stack = new Stack<(int, Game)>();

        while (stack.Count < gameCount)
        {
            var stackGameIds = stack.Select(s => s.Item2).Select(g2 => g2.Id).ToList();
            var gamesLeft = games.Where(g => !stackGameIds.Contains(g.Id)).ToList();
            stack.Push((0, gamesLeft.First()));
            while (!Verify(stack))
            {
                stack = Pop(stack);
            }
        }

        var schedule = BuildSchedule(stack);
        // schedule = ScheduleByes(schedule);
        return schedule;
    }

    private Dictionary<int, List<Game>> ScheduleByes(Dictionary<int, List<Game>> schedule)
    {
        // TODO: pruning
        var teamIds = new List<Guid>(); // TODO: maybe dictionary
        var finalCount = schedule[0].Count / 2;
        // game1 index, game2 index, week
        var stack = new Stack<(int, int, int)>();
        stack.Push((0, 1, _byeWeeks[0]));
        teamIds.AddRange(schedule[_byeWeeks[0]][0].Teams.Select(t => t.Id));
        teamIds.AddRange(schedule[_byeWeeks[0]][1].Teams.Select(t => t.Id));
        while (stack.Count < finalCount)
        {
            var lastItem = stack.Peek();
            var validGamesLeft = schedule[lastItem.Item3 + 1]
                .Where(g => !teamIds.Contains(g.Home.Id) && !teamIds.Contains(g.Visitor.Id))
                .ToList();

            while (validGamesLeft.Count > 1)
            {
                stack.Push((schedule[lastItem.Item3 + 1].IndexOf(validGamesLeft[0]), schedule[lastItem.Item3 + 1].IndexOf(validGamesLeft[1]), lastItem.Item3 + 1));
                teamIds.AddRange(validGamesLeft[0].Teams.Select(t => t.Id));
                teamIds.AddRange(validGamesLeft[1].Teams.Select(t => t.Id));
                if (!Verify(stack, schedule))
                {
                    stack.Pop();
                    teamIds.Remove(validGamesLeft[0].Home.Id);
                    teamIds.Remove(validGamesLeft[0].Visitor.Id);
                    teamIds.Remove(validGamesLeft[1].Home.Id);
                    teamIds.Remove(validGamesLeft[1].Visitor.Id);
                }

                validGamesLeft = validGamesLeft.Slice(2, validGamesLeft.Count - 2);
            }
/**
            stack.Push((0, 1, lastItem.Item3 + 1));
            teamIds.AddRange(schedule[lastItem.Item3 + 1][0].Teams.Select(t => t.Id));
            teamIds.AddRange(schedule[lastItem.Item3 + 1][1].Teams.Select(t => t.Id));
            while (!Verify(stack, schedule))
            {
                var poppedItem = stack.Pop();
                if (poppedItem.Item2 == 15 && poppedItem.Item1 == 14)
                {
                    // end of line for week, need to pop last weeks game now
                }
                else if (poppedItem.Item2 == 15)
                {
                    stack.Push((poppedItem.Item1 + 1, poppedItem.Item1 + 2, poppedItem.Item3));
                }
                else
                {
                    stack.Push((poppedItem.Item1, poppedItem.Item2 + 1, poppedItem.Item3));
                }
            }
**/
        }

        var finalWeek = new List<Game>();
        foreach (var item in stack)
        {
            finalWeek.Add(schedule[item.Item3][item.Item1]);
            schedule[item.Item3].Remove(schedule[item.Item3][item.Item1]);
            finalWeek.Add(schedule[item.Item3][item.Item2]);
            schedule[item.Item3].Remove(schedule[item.Item3][item.Item2]);
        }

        schedule.Add(schedule.Count, finalWeek);

        return schedule;
    }

    private bool Verify(Stack<(int, int, int)> stack, Dictionary<int, List<Game>> schedule)
    {
        var teamIds = new Dictionary<Guid, bool>();
        foreach (var item in stack)
        {
            var week = schedule[item.Item3];
            foreach (var team in week[item.Item1].Teams)
            {
                if (teamIds.ContainsKey(team.Id))
                {
                    return false;
                }

                teamIds.Add(team.Id, true);
            }

            foreach (var team in week[item.Item2].Teams)
            {
                if (teamIds.ContainsKey(team.Id))
                {
                    return false;
                }

                teamIds.Add(team.Id, true);
            }
        }

        return true;
    }

    private Stack<(int, Game)> Pop (Stack<(int, Game)> stack)
    {
        var gameStack = stack.Pop();
        if (gameStack.Item1 <= 17)
        {
            stack.Push((gameStack.Item1 + 1, gameStack.Item2));
            return stack;
        }
        else
        {
            stack.Pop();
            return Pop(stack);
        }
    }

    private Dictionary<int, List<Game>> BuildSchedule(Stack<(int, Game)> stack)
    {
        var schedule = new Dictionary<int, List<Game>>();
        foreach (var g in stack)
        {
            if (schedule.ContainsKey(g.Item1))
            {
                schedule[g.Item1].Add(g.Item2);
            }
            else
            {
                schedule.Add(g.Item1, new List<Game> { g.Item2 });
            }
        }

        return schedule;
    }

    private bool Verify(Stack<(int, Game)> stack, int weekCount = 18, int minByeWeeks = 8, int maxByeWeeks = 10)
    {
        var schedule = BuildSchedule(stack);
/**
        if (schedule.Count > weekCount)
        {
            return false;
        }

        if (schedule.Count != weekCount)
        {
            if (stack.Count > ((weekCount) * 13))
            {
                return false;
            }
        }
        else
        {
            if (stack.Count > ((weekCount) * 13))
            {
                var fullWeekCount = schedule.Count(s => s.Value.Count == weekCount);
                if (!(fullWeekCount >= 8 && fullWeekCount <= 10))
                {
                    return false;
                }
            }
        }
**/

        foreach (var week in schedule)
        {
            var weekTeams = new List<Guid>();
            foreach (var game in week.Value)
            {
                if (weekTeams.Contains(game.Home.Id) || weekTeams.Contains(game.Visitor.Id))
                {
                    return false;
                }
                weekTeams.AddRange(game.Teams.Select(t => t.Id));
            }
        }
        return true;
    }

    private List<Game> PrepareSchedule(int year, League league)
    {
        return GenerateScheduleGames(year, league.Conferences);
    }

    private Game SelectGame(List<Game> games, List<Guid> takenTeamIds)
    {
        var selectedGames = games
            .Where(g => !takenTeamIds.Contains(g.Home.Id) &&
                !takenTeamIds.Contains(g.Visitor.Id))
            .ToList();
        return selectedGames[_random.Next(0, selectedGames.Count - 1)];
    }

    private List<Game> GenerateScheduleGames(int year, List<Conference> conferences)
    {
        var games = new List<Game>();

        foreach (var conference in conferences)
        {
            games.AddRange(GenerateDivisionGames(conference.Divisions));
        }

        games.AddRange(GenerateConferenceGames(year, conferences));
        games.AddRange(GenerateNonConferenceGames(year, conferences));
        games.AddRange(GenerateConferenceRankingGames(year, conferences));
        games.AddRange(GenerateNonConferenceRankedGames(year, conferences));

        return games;
    }

    // Six games against divisional opponents
    // two games per team, one at home and one on the road.
    private List<Game> GenerateDivisionGames(List<Division> divisions)
    {
        var games = new List<Game>();

        foreach (var division in divisions)
        {
            foreach (var team in division.Teams)
            {
                var opponents = division.Teams.Where(t => t.Id != team.Id);
                foreach (var opponent in opponents)
                {
                    games.Add(new Game
                    {
                        Visitor = team,
                        Home = opponent,
                        IsConferenceGame = true,
                        IsDivisionalGame = true
                    });
                }
            }
        }

        return games;
    }

    // Four games against teams from a division within its conference
    // two games at home and two on the road.
    private List<Game> GenerateConferenceGames(int year, List<Conference> conferences)
    {
        var games = new List<Game>();
        var o = (year % 3) + 1;
        var d1Indexes = new int[] { 0, o };
        var d2 = new List<int> { 1, 2, 3 };
        d2.Remove(o);
        var d2Indexes = d2.ToArray();

        foreach (var conference in conferences)
        {
            var divisions = conference.Divisions.ToArray();
            games.AddRange(GenerateConferenceGames(divisions[d1Indexes[0]], divisions[d1Indexes[1]], 2, 2));
            games.AddRange(GenerateConferenceGames(divisions[d2Indexes[0]], divisions[d2Indexes[1]], 2, 2));
        }

        return games;
    }

    private List<Game> GenerateConferenceGames(Division d1, Division d2, int maxHomeGames, int maxVisitorGames)
    {
        var tupleGames = new List<(Team, Team)>();
        var gameStack = new Stack<(Team, Team, bool)>();

        foreach (var team in d1.Teams)
        {
            foreach (var t in d2.Teams)
            {
                tupleGames.Add((t, team));
            }
        }
        var games = CreateGames(tupleGames, maxHomeGames, maxVisitorGames, true, false);
        return games;
    }

    // Four games against teams from a division in the other conference
    // two games at home and two on the road.
    private List<Game> GenerateNonConferenceGames(int year, List<Conference> conferences)
    {
        var games = new List<Game>();

        var o = (year % 3) + 1;
        var d1Indexes = new int[] { 0, o };
        var d2 = new List<int> { 1, 2, 3 };
        d2.Remove(o);
        var d2Indexes = d2.ToArray();

        games.AddRange(GenerateConferenceGames(conferences[0].Divisions[d1Indexes[0]], conferences[1].Divisions[d1Indexes[1]], 2, 2));
        games.AddRange(GenerateConferenceGames(conferences[0].Divisions[d2Indexes[0]], conferences[1].Divisions[d2Indexes[1]], 2, 2));
        
        games.AddRange(GenerateConferenceGames(conferences[1].Divisions[d1Indexes[0]], conferences[0].Divisions[d1Indexes[1]], 2, 2));
        games.AddRange(GenerateConferenceGames(conferences[1].Divisions[d2Indexes[0]], conferences[0].Divisions[d2Indexes[1]], 2, 2));

        return games;
    }

    private List<Game> CreateGames(
        List<(Team, Team)> tempGames,
        int maxHomeGames,
        int maxVisitorGames,
        bool isConference,
        bool isDivision)
    {
        var totalCount = tempGames.Count;
        var gameStack = new Stack<(Team, Team, bool)>();

        while (gameStack.Count != totalCount)
        {
            var g = tempGames.First();
            tempGames.Remove(g);
            gameStack.Push((g.Item1, g.Item2, false));

            while (!Verify(gameStack, maxHomeGames, maxVisitorGames))
            {
                var keepPopping = true;
                var p = gameStack.Pop();
                while (keepPopping)
                {
                    if (!p.Item3)
                    {
                        keepPopping = false;
                        gameStack.Push((p.Item2, p.Item1, true));
                    }
                    else
                    {
                        tempGames.Add((p.Item1, p.Item2));
                    }
                }
            }
        }

        return gameStack
            .Select(g => new Game
                {
                    Home = g.Item1,
                    Visitor = g.Item2,
                    IsConferenceGame = isConference,
                    IsDivisionalGame = isDivision
                })
            .ToList();
    }

    private bool Verify(Stack<(Team, Team, bool)> games, int maxHomeGames, int maxVisitorGames)
    {
        var homeGamesCount = new Dictionary<Guid, int>();
        var visitorGamesCount = new Dictionary<Guid, int>();
        foreach (var game in games)
        {
            var homeId = game.Item1.Id;
            var visitorId = game.Item2.Id;
            if (homeGamesCount.ContainsKey(homeId))
            {
                homeGamesCount[homeId]++;
                if (homeGamesCount[homeId] > maxHomeGames)
                {
                    return false;
                }
            }
            else
            {
                homeGamesCount[homeId] = 1;
            }

            if (visitorGamesCount.ContainsKey(visitorId))
            {
                visitorGamesCount[visitorId]++;
                if (visitorGamesCount[visitorId] > maxVisitorGames)
                {
                    return false;
                }
            }
            else
            {
                visitorGamesCount[visitorId] = 1;
            }
        }

        return true;
    }

    // Two games against teams from the two remaining divisions in its own conference
    // one game at home and one on the road. Matchups are based on division ranking from the previous season.
    private List<Game> GenerateConferenceRankingGames(int year, List<Conference> conferences)
    {
        var tupleGames = new List<(Team, Team)>();

        var o = (year % 3) + 1;
        var d1Indexes = new int[] { 0, o };
        var d2 = new List<int> { 1, 2, 3 };
        d2.Remove(o);
        var d2Indexes = d2.ToArray();

        foreach (var conference in conferences)
        {
            foreach (var index in d1Indexes)
            {
                for (var i = 0; i < 4; i++)
                {
                    foreach (var d2Index in d2Indexes)
                    {
                        tupleGames.Add((conference.Divisions[index].Teams[i], conference.Divisions[d2Index].Teams[i]));
                    }
                }
            }
        }

        var games = CreateGames(tupleGames, 1, 1, true, false);
        return games;
    }

    // The 17th game is an additional game against a non-conference opponent from a division that the team is not scheduled to play.
    // Matchups are based on division ranking from the previous season.
    private List<Game> GenerateNonConferenceRankedGames(int year, List<Conference> conferences)
    {
        var games = new List<Game>();

        var o = (year % 3) + 1;
        var d1Indexes = new int[] { 0, o };
        var d2Indexes = new List<int> { 1, 2, 3 };
        d2Indexes.Remove(o);

        for (int cIndex = 0; cIndex < d2Indexes.Count; cIndex++)
        {
            for (var i = 0; i < 4; i++)
            {
                var r = _random.Next(0, 1);
                games.Add(new Game
                {
                    Home = r == 0 ? conferences[0].Divisions[d1Indexes[cIndex]].Teams[i] : conferences[1].Divisions[d2Indexes[cIndex]].Teams[i],
                    Visitor = r == 0 ? conferences[1].Divisions[d2Indexes[cIndex]].Teams[i] : conferences[0].Divisions[d1Indexes[cIndex]].Teams[i]
                });
                // could do this with another loop?
                games.Add(new Game
                {
                    Home = r == 0 ? conferences[0].Divisions[d2Indexes[cIndex]].Teams[i] : conferences[1].Divisions[d1Indexes[cIndex]].Teams[i],
                    Visitor = r == 0 ? conferences[1].Divisions[d1Indexes[cIndex]].Teams[i] : conferences[0].Divisions[d2Indexes[cIndex]].Teams[i]
                });
            }
        }

        return games;
    }
}