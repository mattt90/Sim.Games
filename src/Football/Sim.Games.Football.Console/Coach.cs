namespace Football.Sim;

public class Coach : Person
{
    public Random Random = new Random();
    public virtual void CallPlay()
    {

    }
}

public class OffenseCoach : Coach
{
    public override void CallPlay()
    {

    }
}

public class DefenseCoach : Coach
{
    public override void CallPlay()
    {

    }
}

public class HeadCoach : Coach
{
    public override void CallPlay()
    {

    }

    public CoinFlipOptions ResolveCoinFlip()
    {
        var options = Enum.GetValues(typeof(CoinFlipOptions));
        return (CoinFlipOptions) options.GetValue(Random.Next(0, options.Length - 2))!;
    }
}

public enum CoinFlipOptions
{
    Defer,
    Receive,
    Kick
}

public enum CoachingArchetype
{
    Aggressive,
    Balanced,
    Conservative
}

public enum PlayPlan
{
    RunPlay,
    FieldGoal,
    Punt,
    Knee
}

public interface ICoachPlayCaller
{

}

public class CoachPlayCaller : ICoachPlayCaller
{
    
}