namespace Football.Sim;

public interface IPlayoffGenerator
{
    void Play(int year, League league, Season season);
}