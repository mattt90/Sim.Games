namespace Football.Sim;

public class Conference
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public List<Division> Divisions { get; set; } = new();
    //public List<Team> PlayoffTeams { get; set; } = new();
}
