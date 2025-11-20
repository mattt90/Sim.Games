namespace Football.Sim;

public class Division
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public List<Team> Teams { get; set; } = new();
    public int TeamCount { get; set; } = 4;
}