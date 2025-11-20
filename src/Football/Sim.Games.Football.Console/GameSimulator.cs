namespace Football.Sim;

public class GameSimulator : IGameSimulator
{
    private Random _random = new Random();
    public void SimulateGame(Game game)
    {
        var homeTeamWins = _random.Next(0, 1) == 1;
        var coinFlipResolution = homeTeamWins ? game.Home.HeadCoach.ResolveCoinFlip() : game.Visitor.HeadCoach.ResolveCoinFlip();
        var isGameOver = false;
        while (!isGameOver)
        {
            
        }
    }
}