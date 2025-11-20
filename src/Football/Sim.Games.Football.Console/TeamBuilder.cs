namespace Football.Sim;

public class TeamBuilder : ITeamBuilder
{
    public Team Build(string name, string city, Guid conferenceId, Guid divisionId)
    {
        return new Team
        {
            Name = name,
            City = city,
            ConferenceId = conferenceId,
            DivisionId = divisionId
        };
    }
}