namespace Sim.Games.Racing;

public class RaceResult
{
    public int Id { get; set; }
    public List<RacePosition> Positions { get; set; } = new();

    public override string ToString()
    {
        return string.Join('\n', Positions.OrderBy(p => p.Tick).ThenByDescending(p => p.Remainder));
    }
}

public class RacePosition
{
    public Racer Racer { get; set; } = new();
    public int Tick { get; set; }
    public int Remainder { get; set; }

    public override string ToString()
    {
        return $"{Racer}: ({Tick}:{Remainder})";
    }
}