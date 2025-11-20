namespace Football.Sim;

public class NflGenerator : ILeagueGenerator
{
    private Random _random;
    private ITieBreakerResolver _tieBreakerResolver;
    public NflGenerator(ITieBreakerResolver tieBreakerResolver)
    {
        _random = new Random();
        _tieBreakerResolver = tieBreakerResolver;
    }

    public List<Team> GenerateNewTeams(List<string> names, List<string> cities, int count)
    {
        return new List<Team>();
    }

    public League Generate(string name, List<string> teamNames, List<string> cities)
    {
        var afc = new Conference
        {
            Name = "American Football Conference",
        };
        var afcConferenceId = afc.Id;
        var afcEastDivisionId = Guid.NewGuid();
        var afcEast = new Division
        {
            Id = afcEastDivisionId,
            Name = "AFC East",
            Teams = new List<Team>
            {
                new Team
                {
                    Name = "Dolphins",
                    City = "Miami",
                    ConferenceId = afcConferenceId,
                    DivisionId = afcEastDivisionId
                },
                new Team
                {
                    Name = "Bills",
                    City = "Buffalo",
                    ConferenceId = afcConferenceId,
                    DivisionId = afcEastDivisionId
                },
                new Team
                {
                    Name = "Jets",
                    City = "New York",
                    ConferenceId = afcConferenceId,
                    DivisionId = afcEastDivisionId
                },
                new Team
                {
                    Name = "Patriots",
                    City = "New England",
                    ConferenceId = afcConferenceId,
                    DivisionId = afcEastDivisionId
                }
            }
        };
        var afcNorthDivisionId = Guid.NewGuid();
        var afcNorth = new Division
        {
            Name = "AFC North",
            Teams = new List<Team>
            {
                new Team
                {
                    Name = "Ravens",
                    City = "Baltimore",
                    ConferenceId = afcConferenceId,
                    DivisionId = afcNorthDivisionId
                },
                new Team
                {
                    Name = "Browns",
                    City = "Clevland",
                    ConferenceId = afcConferenceId,
                    DivisionId = afcNorthDivisionId
                },
                new Team
                {
                    Name = "Steelers",
                    City = "Pittsburg",
                    ConferenceId = afcConferenceId,
                    DivisionId = afcNorthDivisionId
                },
                new Team
                {
                    Name = "Bengals",
                    City = "Cincinati",
                    ConferenceId = afcConferenceId,
                    DivisionId = afcNorthDivisionId
                }
            }
        };
        var afcSouthDivisionId = Guid.NewGuid();
        var afcSouth = new Division
        {
            Name = "AFC South",
            Teams = new List<Team>
            {
                new Team
                {
                    Name = "Jaguars",
                    City = "Jacksonville",
                    ConferenceId = afcConferenceId,
                    DivisionId = afcSouthDivisionId
                },
                new Team
                {
                    Name = "Colts",
                    City = "Indianapolis",
                    ConferenceId = afcConferenceId,
                    DivisionId = afcSouthDivisionId
                },
                new Team
                {
                    Name = "Texans",
                    City = "Houstan",
                    ConferenceId = afcConferenceId,
                    DivisionId = afcSouthDivisionId
                },
                new Team
                {
                    Name = "Titans",
                    City = "Tenessee",
                    ConferenceId = afcConferenceId,
                    DivisionId = afcSouthDivisionId
                }
            }
        };
        var afcWestDivisionId = Guid.NewGuid();
        var afcWest = new Division
        {
            Name = "AFC West",
            Teams = new List<Team>
            {
                new Team
                {
                    Name = "Chiefs",
                    City = "Kansas City",
                    ConferenceId = afcConferenceId,
                    DivisionId = afcWestDivisionId
                },
                new Team
                {
                    Name = "Broncos",
                    City = "Denver",
                    ConferenceId = afcConferenceId,
                    DivisionId = afcWestDivisionId
                },
                new Team
                {
                    Name = "Raiders",
                    City = "Las Vegas",
                    ConferenceId = afcConferenceId,
                    DivisionId = afcWestDivisionId
                },
                new Team
                {
                    Name = "Chargers",
                    City = "Los Angelos",
                    ConferenceId = afcConferenceId,
                    DivisionId = afcWestDivisionId
                }
            }
        };
        afc.Divisions = new List<Division>
        {
            afcEast,
            afcNorth,
            afcSouth,
            afcWest
        };

        var nfc = new Conference
        {
            Name = "National Football Conference",
        };
        var nfcConferenceId = nfc.Id;
        var nfcEastDivisionId = Guid.NewGuid();
        var nfcEast = new Division
        {
            Name = "NFC East",
            Teams = new List<Team>
            {
                new Team
                {
                    Name = "Cowboys",
                    City = "Dallas",
                    ConferenceId = nfcConferenceId,
                    DivisionId = nfcEastDivisionId
                },
                new Team
                {
                    Name = "Eagles",
                    City = "Philladelphia",
                    ConferenceId = nfcConferenceId,
                    DivisionId = nfcEastDivisionId
                },
                new Team
                {
                    Name = "Giants",
                    City = "New York",
                    ConferenceId = nfcConferenceId,
                    DivisionId = nfcEastDivisionId
                },
                new Team
                {
                    Name = "Commanders",
                    City = "Washington",
                    ConferenceId = nfcConferenceId,
                    DivisionId = nfcEastDivisionId
                }
            }
        };
        var nfcNorthDivisionId = Guid.NewGuid();
        var nfcNorth = new Division
        {
            Name = "NFC North",
            Teams = new List<Team>
            {
                new Team
                {
                    Name = "Lions",
                    City = "Detroit",
                    ConferenceId = nfcConferenceId,
                    DivisionId = nfcNorthDivisionId
                },
                new Team
                {
                    Name = "Vikings",
                    City = "Minisota",
                    ConferenceId = nfcConferenceId,
                    DivisionId = nfcNorthDivisionId
                },
                new Team
                {
                    Name = "Packers",
                    City = "Green Bay",
                    ConferenceId = nfcConferenceId,
                    DivisionId = nfcNorthDivisionId
                },
                new Team
                {
                    Name = "Bears",
                    City = "Chicago",
                    ConferenceId = nfcConferenceId,
                    DivisionId = nfcNorthDivisionId
                }
            }
        };
        var nfcSouthDivisionId = Guid.NewGuid();
        var nfcSouth = new Division
        {
            Name = "NFC South",
            Teams = new List<Team>
            {
                new Team
                {
                    Name = "Buckanears",
                    City = "Tampa Bay",
                    ConferenceId = nfcConferenceId,
                    DivisionId = nfcSouthDivisionId
                },
                new Team
                {
                    Name = "Saints",
                    City = "New Orleans",
                    ConferenceId = nfcConferenceId,
                    DivisionId = nfcSouthDivisionId
                },
                new Team
                {
                    Name = "Falcons",
                    City = "Atlanta",
                    ConferenceId = nfcConferenceId,
                    DivisionId = nfcSouthDivisionId
                },
                new Team
                {
                    Name = "Panthers",
                    City = "Carolina",
                    ConferenceId = nfcConferenceId,
                    DivisionId = nfcSouthDivisionId
                }
            }
        };
        var nfcWestDivisionId = Guid.NewGuid();
        var nfcWest = new Division
        {
            Name = "NFC West",
            Teams = new List<Team>
            {
                new Team
                {
                    Name = "49ers",
                    City = "San Fransisco",
                    ConferenceId = nfcConferenceId,
                    DivisionId = nfcWestDivisionId
                },
                new Team
                {
                    Name = "Rams",
                    City = "Los Angelos",
                    ConferenceId = nfcConferenceId,
                    DivisionId = nfcWestDivisionId
                },
                new Team
                {
                    Name = "Seahawks",
                    City = "Seatle",
                    ConferenceId = nfcConferenceId,
                    DivisionId = nfcWestDivisionId
                },
                new Team
                {
                    Name = "Cardinals",
                    City = "Arizona",
                    ConferenceId = nfcConferenceId,
                    DivisionId = nfcWestDivisionId
                }
            }
        };
        nfc.Divisions = new List<Division>
        {
            nfcEast,
            nfcNorth,
            nfcSouth,
            nfcWest
        };

        var nfl = new League(_tieBreakerResolver)
        {
            Name = "National Football League",
            Conferences = new List<Conference>
            {
                afc,
                nfc
            }
        };

        return nfl;
    }
}