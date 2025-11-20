namespace Football.Sim;

public class StatsRandomizerOptions
{
    public Dictionary<GradeClass, Dictionary<Grade, AttributeGradeRange>> Stats { get; set; } = new();
    public Dictionary<Position, Dictionary<string, GradeClass>> Attributes { get; set; } = new();
}
