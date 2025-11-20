using Sim.Games.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Sim.Games.Data.Models;

public class Game : BaseModel<Game>
{
    [ForeignKey(nameof(Season)), Required]
    public int SeasonId { get; set; }
    public GameType GameType { get; set; }
    public int Week { get; set; }
    [ForeignKey(nameof(Team)), Required]
    public int HomeTeamId { get; set; }
    [ForeignKey(nameof(Team)), Required]
    public int VisitorTeamId { get; set; }
    public Outcome Outcome { get; set; }
    public int HomeScore { get; set; }
    public int VisitorScore { get; set; }
    public override void Map(Game body)
    {
        base.Map(body);

        SeasonId = body.SeasonId;
        GameType = body.GameType;
        Week = body.Week;
        HomeTeamId = body.HomeTeamId;
        VisitorTeamId = body.VisitorTeamId;
        Outcome = body.Outcome;
        HomeScore = body.HomeScore;
        VisitorScore = body.VisitorScore;
    }
}

public enum Outcome
{
    NotPlayed,
    Draw,
    HomeWin,
    VisitorWin
}

public enum GameType
{
    Preseason,
    Season,
    PostSeason
}