namespace Sim.Games.Racing;

public class Race
{
    public int Id { get; set; }
    public List<RacerLocation> Racers { get; set; } = new();
    public int Length { get; set; }
    public int SegmentLength { get; set; }
    public RaceResult Results { get; set; } = new();
    public int _ticks { get; set; }

    public RaceGameData ToGameData()
    {
        return new RaceGameData
        {
            Id = Id,
            Length = Length,
            Time = _ticks,
            Racers = Racers.Select(r => r.ToGameData()).ToList(),
            GameName = "Race"
        };
    }

    public void Run()
    {
        while (!RunTick())
        {

        }
    }

    public bool RunTick()
    {
        var finishedRacers = 0;
        foreach (var r in Racers)
        {
            if (r.TotalDistance >= Length)
            {
                finishedRacers++;
                continue;
            }

            r.TotalDistance += r.CurrentSpeed;
            r.SegmentDistance += r.CurrentSpeed;
            r.Move();

            if (r.TotalDistance >= Length)
            {
                finishedRacers++;
                Results.Positions.Add(
                    new RacePosition
                    {
                        Racer = r,
                        Tick = _ticks,
                        Remainder = 0 - (Length - r.TotalDistance)
                    });
                continue;
            }

            if (r.SegmentDistance >= SegmentLength)
            {
               r.SegmentDistance = 0 - (SegmentLength - r.SegmentDistance);
               r.CurrentSegment++;
               r.ChangeSpeed();

               //Console.WriteLine(r.Key);
            }

            Console.WriteLine($"({r}) Tick: {_ticks} Total Distance: {r.TotalDistance} Segment Distance: {r.SegmentDistance}");
        }

        _ticks++;
        return finishedRacers == Racers.Count;
    }
}

public class RacerLocation : Racer
{
    public RacerLocation(Racer racer)
    {
        Id = racer.Id;
        MaxSpeed = racer.MaxSpeed;
        MinSpeed = racer.MinSpeed;
        Acceleration = racer.Acceleration;
        CurrentSpeed = racer.CurrentSpeed;
        AccelerationTicks = racer.AccelerationTicks;
    }

    public RacerData ToGameData()
    {
        return new RacerData
        {
            Id = Id,
            Position = TotalDistance,
            Name = $"{this}" // TODO: actual name
        };
    }

    public int TotalDistance { get; set; }
    public int SegmentDistance { get; set; }
    public int CurrentSegment { get; set; }
}
