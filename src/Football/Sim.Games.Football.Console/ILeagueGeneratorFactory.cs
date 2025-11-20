namespace Football.Sim;

public interface ILeagueGeneratorFactory
{
    ILeagueGenerator Get(string name);
}