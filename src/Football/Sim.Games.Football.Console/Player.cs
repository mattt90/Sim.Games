namespace Football.Sim;

public class Player : Person
{
    public int Jersey { get; set; }
    public int YearsPro { get; set; }
    public Archetype Archetype { get; set; }
    public Position Position { get; set; } = new();
    public PlayerAttributes Attributes { get; set; } = new();
}

public enum Archetype
{

}

// https://www.maddenratings.com/travis-kelce
public class PlayerAttributes
{
    public int QbOverall 
    {
        get
        {
            return (int)((Awareness * 0.16) + (ThrowPower * 0.25) + (ShortThrowAccuracy * 0.18)+(MediumThrowAccuracy * 0.18) + (DeepThrowAccuracy * 0.12) + (ThrowOnRun * 0.03) + (ThrowUnderPressure * 0.05) + (PlayAction * 0.03));
        }
    }
    public int Acceleration { get; set; }
    public int Speed { get; set; }
    public int Agility { get; set; }
    public int Awareness { get; set; }
    public int Jumping { get; set; }
    public int Strength { get; set; }
    public int Toughness { get; set; }
    public int Stamina { get; set; }
    public int Injury { get; set; }
    public int GeneralRatings
    {
        get 
        {
            return (Acceleration + Speed + Agility + Awareness + Jumping + Strength + Toughness + Stamina + Injury) / 9;
        }
    }

    public int ShortThrowAccuracy { get; set; }
    public int MediumThrowAccuracy { get; set; }
    public int DeepThrowAccuracy { get; set; }
    public int ThrowPower { get; set; }
    public int ThrowOnRun { get; set; }
    public int ThrowUnderPressure { get; set; }
    public int PlayAction { get; set; }
    public int PassingSpecific
    {
        get
        {
            return (ShortThrowAccuracy + MediumThrowAccuracy + DeepThrowAccuracy + ThrowPower + ThrowOnRun + ThrowUnderPressure + PlayAction) / 7;
        }
    }

    public int Catching { get; set; }
    public int CatchInTraffic { get; set; }
    public int SpectacularCatch { get; set; }
    public int ShortRouteRunning { get; set; }
    public int MediumRouteRunning { get; set; }
    public int DeepRouteRunning { get; set; }
    public int Release { get; set; }
    public int Receiving
    {
        get
        {
            return (Catching + CatchInTraffic + SpectacularCatch + ShortRouteRunning + MediumRouteRunning + DeepRouteRunning + Release) / 7;
        }
    }
    public int BcVision { get; set; }
    public int Carrying { get; set; }
    public int Trucking { get; set; }
    public int StiffArm { get; set; }
    public int SpinMove { get; set; }
    public int JukeMove { get; set; }
    public int BreakTackle { get; set; }
    public int BreakSack { get; set; }
    public int ChangeOfDirection { get; set; }
    public int BallCarrier
    {
        get
        {
            return (BcVision + Carrying + Trucking + StiffArm + SpinMove + JukeMove + BreakTackle + BreakSack + ChangeOfDirection) / 9;
        }
    }
    public int Tackle { get; set; }
    public int PowerMoves { get; set; }
    public int FinesseMoves { get; set; }
    public int BlockShedding { get; set; }
    public int Pursuit { get; set; }
    public int PlayRecognition { get; set; }
    public int ManCoverage { get; set; }
    public int ZoneCoverage { get; set; }
    public int HitPower { get; set; }
    public int Press { get; set; }
    public int Defense
    {
        get
        {
            return (Tackle + PowerMoves + FinesseMoves + BlockShedding + Pursuit + PlayRecognition + ManCoverage + ZoneCoverage + HitPower + Press) / 10;
        }
    }

    public int RunBlock { get; set; }
    public int PassBlock { get; set; }
    public int ImpactBlocking { get; set; }
    public int RunBlockPower { get; set; }
    public int RunBlockFinesse { get; set; }
    public int PassBlockPower { get; set; }
    public int PassBlockFinesse { get; set; }
    public int LeadBlock { get; set; }
    public int Blocking
    {
        get
        {
            return (RunBlock + PassBlock + ImpactBlocking + RunBlockPower + RunBlockFinesse + PassBlockPower + PassBlockFinesse + LeadBlock) / 8;
        }
    }
    public int KickPower { get; set; }
    public int Accuracy { get; set; }
    public int KickReturn { get; set; }
    public int Kicking
    {
        get
        {
            return (KickPower + Accuracy + KickReturn) / 3;
        }
    }
}