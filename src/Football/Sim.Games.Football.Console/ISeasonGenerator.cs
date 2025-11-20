namespace Football.Sim;

public interface ISeasonGenerator
{
    Season Generate(int year, League league);
}