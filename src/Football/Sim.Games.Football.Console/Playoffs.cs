namespace Football.Sim;

public class Playoffs
{
    public int Id { get; set; }
    public int Year { get; set; }
    public List<ConferencePlayoffSeeds> Seeds { get; set; } = new(); 
    //public Dictionary<int, List<Game>> Schedule { get; set; } = new();
    public List<Game> WildCardGames { get; set; } = new();
    public List<Game> DivisionGames { get; set; } = new();
    public List<Game> ConferenceGames { get; set; } = new();
    public Game SuperBowl { get; set; } = new();
}

public class ConferencePlayoffSeeds
{
    public Team OneSeed { get; set; } = new();
    public Team TwoSeed { get; set; } = new();
    public Team ThreeSeed { get; set; } = new();
    public Team FourSeed { get; set; } = new();
    public Team FiveSeed { get; set; } = new();
    public Team SixSeed { get; set; } = new();
    public Team SevenSeed { get; set; } = new();

    public void Print()
    {
        Console.WriteLine($"Playoffs: \n{OneSeed.Print()}\n{TwoSeed.Print()}\n{ThreeSeed.Print()}\n{FourSeed.Print()}\n{FiveSeed.Print()}\n{SixSeed.Print()}\n{SevenSeed.Print()}");
    }
}