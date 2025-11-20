namespace Football.Sim;

public class Season
{
    public int Id { get; set; }
    public int Year { get; set; }
    //public List<List<Game>> Schedule { get; set; } = new();
    public Dictionary<int, List<Game>> Schedule { get; set; } = new();
    public List<Game> RegularSeasonGames { get; set; } = new();
    public Playoffs Playoffs { get; set; } = new();
    private bool _display = false;

    public void Play(int week)
    {
        if (_display)
            Console.WriteLine($"\nWeek {week + 1}");
        foreach (var game in Schedule[week])
        {
            game.Play();
            if (_display)
                game.Print();
        }
    }
    public void Play()
    {
        Console.WriteLine($"Starting season {Year}!");
        //foreach (var game in RegularSeasonGames)
        //foreach (var week in season.Schedule)
        for (var i = 0; i < Schedule.Count; i++)
        {
            Console.WriteLine($"\nWeek {i + 1}");
            foreach (var game in Schedule[i])
            {
                var victor = game.Play();
                game.Print();
            }
        }
    }
}