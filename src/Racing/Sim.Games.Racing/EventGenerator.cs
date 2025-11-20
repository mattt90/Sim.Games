using System.Text.Json.Serialization;

namespace Sim.Games.Racing;

public class EventGenerator
{
    public EventGenerator()
    {
        _random = new Random();
        _gameplayGenerator = new GameplayGenerator();
    }
    private Random _random;
    private IGameplay? _gameplay;
    private GameplayGenerator _gameplayGenerator;

    public EventState NextMove()
    {
        switch (_state.Status)
        {
            case EventStatus.None:
            case EventStatus.New:
                (_gameplay, _state) = _gameplayGenerator.SelectGame();
                //_state.Status = EventStatus.Initalized;

                // select game
                return _state;
            case EventStatus.Initalized:
                // End of initialization
                var data = _gameplay!.Init(); // TODO: combine with SelectGame step
                _state.Status = EventStatus.Running;
                _state.Data = data;
                return _state;
            case EventStatus.Running:
                // game loop
                var (isDone, moveData) = _gameplay!.NextMove();
                if (isDone)
                {
                    _state.Status = EventStatus.Done;
                }
                _state.Data = moveData;
                return _state;
            case EventStatus.Done:
                // Change game and or Commercial
                _state.Status = EventStatus.New;
                return _state;
            default:
                return _state;
        }
    }

    private EventState _state = new ();
}

public class EventState
{
    public string GameName { get; set; } = string.Empty;
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public EventStatus Status { get; set; }
    public GameData? Data { get; set; }  // TODO: Maybe abstraction
    public int DelayMilliseconds { get; set; } = 2000; // 2 seconds
}

public enum EventStatus
{
    None,
    New,
    Initalized,
    Running,
    Done // maybe a replay & show results
}

[JsonDerivedType(typeof(RaceGameData))]
public class GameData
{
    public Guid DataId { get; set; } = Guid.NewGuid();
    public string GameName { get; set; } = string.Empty;
}

public class RaceGameData : GameData
{
    public int Id { get; set; }
    public int Length { get; set; }
    public int Time { get; set; }
    public List<RacerData> Racers { get; set; } = new();
}

public class RacerData
{
    public int Id { get; set; }
    public int Position { get; set; }
    public string Name { get; set; } = string.Empty;
}

public interface IGameplay
{
    GameData Init();
    (bool, GameData) NextMove();
}

public class RaceGameplay : IGameplay
{
    public GameData Init()
    {
        var racerGenerator = new RacerGenerator
        {
            TotalPoints = 5,
            MaxCategory = 5,
            BaseMaxSpeed = 20,
            BaseMinSpeed = 5,
            BaseAcceleration = 0,
            AccelerationTicks = 2
        };
        var racers = racerGenerator.GenerateRacers(20);
        var raceLocations = racers.Select(r => new RacerLocation(r)).ToList();
        var raceGenerator = new RaceGenerator(raceLocations, 500, 10);
        _race = raceGenerator.Generate();
        return _race.ToGameData();
    }

    public (bool, GameData) NextMove()
    {
        var isDone = _race.RunTick();
        return (isDone, _race.ToGameData());
    }

    private Race _race = new();
}

public class GameplayGenerator
{
    public (IGameplay, EventState) SelectGame()
    {
        return (new RaceGameplay(),
            new EventState
            {
                GameName = "Race", // TODO: not needed?
                Status = EventStatus.Initalized,
                Data = new GameData
                {
                    GameName = "Race" // TODO: do better
                }
            });
    }
}