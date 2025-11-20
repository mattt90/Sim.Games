namespace Football.Sim;

public interface IPlayerGenerator
{
    Player Generate(Position position);
}