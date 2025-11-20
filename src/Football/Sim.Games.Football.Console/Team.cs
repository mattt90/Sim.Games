namespace Football.Sim;

public class Team
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public int HomeWins { get; set; }
    public int HomeLosses { get; set; }
    public int HomeTies { get; set; }
    public int Wins { get; set; }
    public int Losses { get; set; }
    public int Ties { get; set; }
    public int DivisionStanding { get; set; }
    public Guid ConferenceId { get; set; }
    public Guid DivisionId { get; set; }
    public int PointsScored { get; set; }
    public int PointsAllowed { get; set; }
    public int TouchdownCount { get; set; }
    public bool IsPlayerTeam { get; set; }
    public Dictionary<Position, List<Player>> Roster { get; set; } = new();
    public HeadCoach HeadCoach { get; set; } = new();
    public OffenseCoach OffenseCoach { get; set; } = new();
    public DefenseCoach DefenseCoach { get; set; } = new();
    public Coach GeneralManager { get; set; } = new(); 
    public double RecordCount
    {
        get
        {
            return Wins + (Ties * 0.5);
        }
    }

    public string Print()
    {
        var homeGames = HomeWins + HomeLosses + HomeTies;
        return $"{City} {Name} ({Wins}-{Losses}-{Ties}) H ({homeGames}) V ({ 17 - homeGames})";
    }

    public void Reset()
    {
        Wins = 0;
        Losses = 0;
        Ties = 0;
        HomeWins = 0;
        HomeLosses = 0;
        HomeTies = 0;
        DivisionStanding = 0;
        PointsScored = 0;
        PointsAllowed = 0;
        TouchdownCount = 0;
    }
}