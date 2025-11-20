namespace Sim.Games.Racing;

public class RacerGenerator
{
    public RacerGenerator()
    {
        _random = new Random();
    }

    private Random _random;
    private int _indexStart;
    public int TotalPoints { get; set; }
    public int MaxCategory { get; set; }
    public int BaseMaxSpeed { get; set; }
    public int BaseMinSpeed { get; set; }
    public int BaseAcceleration { get; set; }
    public int AccelerationTicks { get; set; }

    public List<Racer> GenerateCombinations()
    {
        // TODO: this is wrong
        var l = new List<Racer>();

        var speed = 0;

        do
        {
            l.Add(new Racer
            {
                Id = _indexStart,
                MaxSpeed = speed + BaseMaxSpeed,
                MinSpeed = BaseMinSpeed + (TotalPoints - speed),
                Acceleration = 0,
                AccelerationTicks = AccelerationTicks,
            });
            speed++;
            _indexStart++;
        }
        while (speed < TotalPoints);

        return l;
    }

    public List<Racer> GenerateRacers(int count = 1)
    {
        var l = new List<Racer>();
        for (var i = 0; i < count; i++)
        {
            var (maxSpeed, minSpeed, acceleration) = GenerateStats();
            var r = new Racer
            {
                Id = _indexStart,
                MaxSpeed = maxSpeed + BaseMaxSpeed,
                MinSpeed = minSpeed + BaseMinSpeed,
                Acceleration = acceleration + BaseAcceleration,
                AccelerationTicks = AccelerationTicks,
            };
            r.ChangeSpeed();
            l.Add(r);
            _indexStart++;
        }

        return l;
    }

    private (int, int, int) GenerateStats()
    {
        var maxSpeedCount = 0;
        var minSpeedCount = 0;
        var accelerationCount = 0;
        while (maxSpeedCount + minSpeedCount + accelerationCount < TotalPoints)
        {
            var r = _random.Next(0, 3);
            switch (r)
            {
                case 0:
                    // TODO: this can be done better
                    if (maxSpeedCount == MaxCategory)
                    {
                        break;
                    }
                    maxSpeedCount++;
                    break;
                case 1:
                    if (minSpeedCount == MaxCategory)
                    {
                        break;
                    }
                    minSpeedCount++;
                    break;
                case 2:
                    if (accelerationCount == MaxCategory)
                    {
                        break;
                    }
                    accelerationCount++;
                    break;
                default:
                    throw new Exception("RacerGenerator:GenerateStats should never throw");
            }
        }

        return (maxSpeedCount, minSpeedCount, accelerationCount);
    }
}
