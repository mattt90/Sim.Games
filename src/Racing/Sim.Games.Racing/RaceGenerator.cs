namespace Sim.Games.Racing;

public class RaceGenerator
{
    public RaceGenerator(List<RacerLocation> racers, int length, int segments)
    {
        _random = new Random();
        _racers = racers;
        _length = length;
        _segments = segments;
    }

    public Race Generate()
    {
        return new Race
        {
            Racers = _racers,
            Length = _length,
            SegmentLength = _length / _segments
        };
    }

    private List<RacerLocation> _racers;
    private int _length;
    private int _segments;
    private Random _random;
}
