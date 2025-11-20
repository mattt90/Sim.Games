namespace Football.Sim;

public interface ITeamBuilder
{
    Team Build(string name, string city, Guid conferenceId, Guid divisionId);
}