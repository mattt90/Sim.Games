namespace Football.Sim;

public class Game
{
    public Game()
    {
        Possession = Home;
        TimeLeft = 15 * 60;
        Quarter = 1;
        Down = 1;
    }
    private Random _random = new Random();
    public Guid Id { get; set; } = Guid.NewGuid();
    public Team Home { get; set; } = new();
    public Team Visitor { get; set; } = new();
    public Team? Victor { get; set; }
    public int HomeScore;
    public int VisitorScore;
    private Team Possession;
    private int TimeLeft;
    private int Quarter;
    private int Down;
    private int _fieldPosition;
    public bool IsPlayoffs { get; set; }
    public bool IsDivisionalGame { get; set; }
    public bool IsConferenceGame { get; set; }
    public List<Team> Teams
    {
        get
        {
            return new List<Team>
            {
                Home,
                Visitor
            };
        }
    }

    public void Print()
    {
        //if (!Home.IsPlayerTeam && !Visitor.IsPlayerTeam)
        //{
        //    return;
        //}

        if (Visitor.IsPlayerTeam)
        {
            Console.ForegroundColor = ConsoleColor.Green;
        }
        Console.Write($"{Visitor.City} {Visitor.Name}");
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(" @ ");
        if (Home.IsPlayerTeam)
        {
            Console.ForegroundColor = ConsoleColor.Green;
        }

        Console.Write($"{Home.City} {Home.Name}");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($": {VisitorScore}-{HomeScore}");
    }

    public Team? FullPlay(bool isPlayoffs = false)
    {
        var num = _random.Next(0, 1);
        Possession = num == 0 ? Home : Visitor;
        PlayHalf();
        Possession = num == 0 ? Visitor : Home;
        PlayHalf();
        if (HomeScore == VisitorScore)
        {
            PlayOvertime(isPlayoffs, false);
        }

        if (!isPlayoffs)
        {
            Home.PointsAllowed = Home.PointsAllowed + VisitorScore;
            Home.PointsScored = Home.PointsScored + HomeScore;
            Visitor.PointsAllowed = Visitor.PointsAllowed + HomeScore;
            Visitor.PointsScored = Visitor.PointsScored + VisitorScore;
        }

        if (HomeScore == VisitorScore)
        {
            Home.Ties++;
            Visitor.Ties++;
            Home.HomeTies++;
            return null;
        }
        
        if (HomeScore > VisitorScore)
        {
            if (!isPlayoffs)
            {
                Home.Wins++;
                Home.HomeWins++;
                Visitor.Losses++;
            }
            Victor = Home;
            return Home;
        }

        if (!isPlayoffs)
        {
            Visitor.Wins++;
            Home.Losses++;
            Home.HomeLosses++;
        }
        Victor = Visitor;
        return Visitor;
    }

    private void PlayOvertime(bool isPlayoffs, bool isSudanDeath)
    {
        TimeLeft = 15 * 60;
        if (isPlayoffs)
        {
            TimeLeft = int.MaxValue;
        }

        var score = PlayDrive();
        if (!isPlayoffs && (score >= 6 || score == 2))
        {
            return;
        }

        do
        {
            PlayDrive();
        }
        while (TimeLeft > 0 && HomeScore == VisitorScore);
    }

    private void PlayHalf(bool isDebug = false)
    {
        PlayQuarter();
        if (isDebug)
        {
            Console.WriteLine("End of Quarter");
        }

        PlayQuarter();
        if (isDebug)
        {
            Console.WriteLine("End of Half");
        }
    }

    private int PlayDrive(bool isDebug = false)
    {
        // TODO: play by play
        int num = _random.Pick(new Dictionary<int, double> 
        { // TODO: Enum
            { 9, 0.01 }, // Turnover by Touchback
            { 8, 0.01 }, // Safety
            { 7, 1.25 }, // Turnover on downs
            { 6, 0.25 }, // Interception
            { 5, 0.25 }, // Fumble
            { 4, 10 }, // Punt 6.25
            { 3, 6.25 }, // Touchdown with two points
            { 2, 45 }, // Touchdown with extra point
            { 1, 6.25 }, // Touchdown with no conversion
            { 0, 35 } // Field Goal
        });

        var secondsOfPossession = _random.Next(1 * 60, 10 * 60); // 5 too short
        if (secondsOfPossession > TimeLeft)
        {
            if (isDebug)
            {
                Console.WriteLine($"Ran out of time {TimeLeft}");
            }
            
            TimeLeft = 0;
            return 0;
        }

        TimeLeft = TimeLeft - secondsOfPossession;
        switch (num)
        {
            case 0:
                if (isDebug)
                    Console.WriteLine($"({secondsOfPossession/60}:{secondsOfPossession%60}) {Possession.City} {Possession.Name} kicked a field goal!");
                return EndPossession(3, Possession.Id, true);
            case 1:
                if (isDebug)
                    Console.WriteLine($"({secondsOfPossession/60}:{secondsOfPossession%60}) {Possession.City} {Possession.Name} scored a touchdown, but missed the PAT!");
                return EndPossession(6, Possession.Id, true);
            case 2:
                if (isDebug)
                    Console.WriteLine($"({secondsOfPossession/60}:{secondsOfPossession%60}) {Possession.City} {Possession.Name} scored a touchdown and kicked the extra point!");
                return EndPossession(7, Possession.Id, true);
            case 3:
                if (isDebug)
                    Console.WriteLine($"({secondsOfPossession/60}:{secondsOfPossession%60}) {Possession.City} {Possession.Name} scored a touchdown and got the two point conversion!");
                return EndPossession(8, Possession.Id, true);
            case 8:
                if (isDebug)
                    Console.WriteLine($"({secondsOfPossession/60}:{secondsOfPossession%60}) {Possession.City} {Possession.Name} saftety!");
                return EndPossession(2, Possession.Id, false);
            case 4:
                if (isDebug)
                    Console.WriteLine($"({secondsOfPossession/60}:{secondsOfPossession%60}) {Possession.City} {Possession.Name} punts!");
                return EndPossession(0, Possession.Id, true);
            case 5:
                if (isDebug)
                    Console.WriteLine($"({secondsOfPossession/60}:{secondsOfPossession%60}) {Possession.City} {Possession.Name} turnover via fumble!");
                return EndPossession(0, Possession.Id, true);
            case 6:
                if (isDebug)
                    Console.WriteLine($"({secondsOfPossession/60}:{secondsOfPossession%60}) {Possession.City} {Possession.Name} turnover via interception!");
                return EndPossession(0, Possession.Id, true);
            case 7:
                if (isDebug)
                    Console.WriteLine($"({secondsOfPossession/60}:{secondsOfPossession%60}) {Possession.City} {Possession.Name} turnover via downs!");
                return EndPossession(0, Possession.Id, true);
            case 9:
                if (isDebug)
                    Console.WriteLine($"({secondsOfPossession/60}:{secondsOfPossession%60}) {Possession.City} {Possession.Name} turnover by touchback!");
                return EndPossession(0, Possession.Id, true);
            default:
                if (isDebug)
                    Console.WriteLine($"({secondsOfPossession/60}:{secondsOfPossession%60}) {Possession.City} {Possession.Name} shouldn't be here!");
                return EndPossession(0, Possession.Id, true);
        }
    }

    private void PlayQuarter()
    {
        TimeLeft = 15 * 60;
        do
        {
            var score = PlayDrive();
        }
        while (TimeLeft > 0);
    }

    private int EndPossession(int points, Guid teamId, bool isTurnover)
    {
        if (points == 6 || points == 7 || points == 8)
        {
            Possession.TouchdownCount = Possession.TouchdownCount + 1;
        }

        if (Home.Id == teamId)
        {
            if (isTurnover)
            {
                VisitorScore += points;
            }
            else
            {
                HomeScore += points;
            }
            Possession = Visitor;
        }
        else
        {
            if (isTurnover)
            {
                HomeScore += points;
            }
            else
            {
                VisitorScore += points;
            }
            Possession = Home;
        }
        return points;
    }

    private Team CoinFlip()
    {
        // visiting team calls flip
        Possession = _random.Next(0, 1) == 1 ? Home : Visitor;
        return Possession;
    }

    private void PlayFullHalf()
    {
        while (TimeLeft > 0)
        {
            PlayPossession(true);
        }
    }

    private void ScorePoints(int points)
    {
        if (Possession.Id == Home.Id)
        {
            Home.PointsScored = Home.PointsScored + points;
            Visitor.PointsAllowed = Visitor.PointsAllowed + points;
            HomeScore = HomeScore +points;
        }
        else
        {
            Visitor.PointsScored = Visitor.PointsScored + points;
            Home.PointsAllowed = Home.PointsAllowed + points;
            VisitorScore = VisitorScore + 1;
        }
    }

    private void RecordTouchdown()
    {
        Possession.TouchdownCount = Possession.TouchdownCount + 1;
        ScorePoints(6);
        
        // TODO: logic to try to go for 2 or not
        var num = _random.Pick(new Dictionary<int, double> 
        {
            { 2, 0.5 },
            { 1, 0.5 }
        });

        if (num == 1)
        {
            var result = _random.Pick(new Dictionary<int, double> 
            {
                { 1, 0.925 },
                { 0, 0.075 }
            });

            if (result == 1)
            {
                ScorePoints(1);
            }
        }
        else
        {
            var result = _random.Pick(new Dictionary<int, double> 
            {
                { 1, 0.494 },
                { 0, 0.516 }
            });

            if (result == 1)
            {
                ScorePoints(2);
            }
        }
    }

    private void PlayKickOff()
    {
        // TODO: Run off clock
        var num = _random.Pick(new Dictionary<int, double> 
        {
            { 2, 25 }, // Run
            { 1, 0.1 }, // Fumble
            { 0, 100 } // Touchback
        });

        if (num == 0)
        {
            _fieldPosition = 25;
            ChangePossession();
        }
        else if (num == 1)
        {
            var n = _random.Next(0, 99);
            if (n == 0)
            {
                // Touchdown for kickoff team
                RecordTouchdown();
                return;
            }

            _fieldPosition = n;
        }
        else
        {
            var n = _random.Next(0, 100);
            if (n == 100)
            {
                ChangePossession();
                RecordTouchdown();
                return;
            }
            _fieldPosition = n;
            ChangePossession();
        }
    }

    private Play CallPlay(bool keepClockRunning)
    {
        if (keepClockRunning)
        {
            TimeLeft = TimeLeft - _random.Next(5, 39);
            // TODO:  TimeRunoff();
        }

        return new Play();
    }

    private (bool, int, bool) RunPlay(bool keepClockRunning, int yardsToGo)
    {
        var play = CallPlay(keepClockRunning);
        int yards;
        bool possessionEnded = false;
        (keepClockRunning, yards, possessionEnded) = play.Simulate(Possession, Possession.Id == Home.Id ? Visitor : Home, Down, yardsToGo, _fieldPosition);
        return (keepClockRunning, yards, possessionEnded);
    }

    private void PlayPossession(bool startsWithKickoff)
    {
        if (startsWithKickoff)
        {
            PlayKickOff();
        }

        var driveCompleted = false;
        var keepClockRunning = false;
        var yardsToGo = 10;
        if (_fieldPosition >= 90)
        {
            yardsToGo = 100 - _fieldPosition;
        }
        while (!driveCompleted)
        {
            // TODO: need to end drive
            var (runningClock, yards, possessionEnded) = RunPlay(keepClockRunning, yardsToGo);
            if (possessionEnded)
            {
                _fieldPosition = _fieldPosition - yards;
                ChangePossession();
                FlipFieldPosition();
                return;
            }
            keepClockRunning = runningClock;
            _fieldPosition = _fieldPosition - yards;
            yardsToGo = yardsToGo - yards;
            if (yardsToGo <= 0)
            {
                yardsToGo = 10;
                if (_fieldPosition >= 90)
                {
                    yardsToGo = 100 - _fieldPosition;
                }
            }
        }
    }

    private void FlipFieldPosition()
    {
        _fieldPosition = 100 - _fieldPosition;
    }

    public void PlayGame()
    {
        var firstPossession = CoinFlip();
        PlayFullHalf();
        if (Home.Id == firstPossession.Id)
        {
            Possession = Visitor;
        }
        else
        {
            Possession = Home;
        }
        PlayFullHalf();
        // Overtime()
        
    }

    public Team? Play(bool isPlayoffs = false)
    {
        return FullPlay(isPlayoffs);
        /**
        var num = _random.Next(0, 100);
        if (num < 55)
        {
            if (!isPlayoffs)
            {
                Home.Wins++;
                Visitor.Losses++;
            }
            Victor = Home;
            return Home;
        }

        if (num < 99)
        {
            if (!isPlayoffs)
            {
                Home.Losses++;
                Visitor.Wins++;
            }
            Victor = Visitor;
            return Visitor;
        }
        
        if (!isPlayoffs)
        {
            Home.Ties++;
            Visitor.Ties++;
            return null;
        }

        // No ties in playoffs
        Victor = Home;
        return Home;
        **/
    }

    private void ChangePossession()
    {
        if (Possession.Id == Home.Id)
        {
            Possession = Visitor;
        }
        else
        {
            Possession = Home;
        }
    }
}