namespace Football.Sim;

public interface ITieBreakerResolver
{
    List<Team> BreakTie(List<Team> teams, List<Game> games);
}