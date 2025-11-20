namespace Football.Sim;

public class LeagueGeneratorFactory : ILeagueGeneratorFactory
{
    private Dictionary<string, ILeagueGenerator> _factory;
    public LeagueGeneratorFactory(
        ITeamBuilder teamBuilder,
        ITieBreakerResolver tieBreakerResolver)
    {
        _factory = new Dictionary<string, ILeagueGenerator>
        {
            { "nfl", new NflGenerator(tieBreakerResolver) },
            { "custom", new LeagueGenerator(teamBuilder, tieBreakerResolver) }
        };
    }
    public ILeagueGenerator Get(string name)
    {
        if (_factory.ContainsKey(name))
        {
            return _factory[name];
        }

        throw new ArgumentException(nameof(name));
    }
}