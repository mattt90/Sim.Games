namespace Football.Sim;

public class SeasonSimulator : ISeasonSimulator
{
    private IPlayoffGenerator _playoffGenerator;
    public SeasonSimulator(IPlayoffGenerator playoffGenerator)
    {
        _playoffGenerator = playoffGenerator;
    }

    public Season SimulateRegularSeason(Season season)
    {
        foreach (var week in season.Schedule)
        {
            season.Play(week.Key);
        }

        return season;
    }

    public void SimulatePlayoffs(Season season, League league)
    {
        _playoffGenerator.Play(season.Year, league, season);
    }
}