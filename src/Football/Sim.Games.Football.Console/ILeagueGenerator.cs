namespace Football.Sim;

public interface ILeagueGenerator
{
    League Generate(string name, List<string> names, List<string> cities);
    List<Team> GenerateNewTeams(List<string> names, List<string> cities, int count);
}