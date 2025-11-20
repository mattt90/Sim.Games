namespace Sim.Games.Racing;

public class Racer 
{
    public Racer()
    {
        _random = new Random();
    }

    public override string ToString()
    {
        return $"Racer {Id} ({MinSpeed}-{MaxSpeed}:{Acceleration}): {CurrentSpeed}";
    }

    private Random _random;
    public int Id { get; set; }
    public int MaxSpeed { get; set; }
    public int MinSpeed { get; set; }
    public int Acceleration { get; set; }
    public int CurrentSpeed { get; set; }
    public int Stamina { get; set; } // TODO: impliment
    public int AccelerationTicks { get; set; }
    private int _currentAccelerationTick;

    public void ChangeSpeed()
    {
        CurrentSpeed = _random.Next(MinSpeed, MaxSpeed + 1);
        _currentAccelerationTick = 0; // TODO: maybe decelerate?
    }

    public void Move()
    {
        if (AccelerationTicks == 0 || Acceleration == 0)
        {
            return;
        }

        if (AccelerationTicks != _currentAccelerationTick)
        {
            _currentAccelerationTick++;
            return;
        }

        _currentAccelerationTick = 0;
        CurrentSpeed = Math.Min(CurrentSpeed + Acceleration, MaxSpeed);
    }
}
