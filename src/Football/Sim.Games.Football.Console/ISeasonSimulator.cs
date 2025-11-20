namespace Football.Sim;

public interface ISeasonSimulator
{
    Season SimulateRegularSeason(Season season);
    void SimulatePlayoffs(Season season, League league);
}