using Sim.Games.Racing;

// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
// start w/ 3 spread 0.5 for spread 1 for min speed
//var racer0 = new Racer(0, 3, 5); // 5-8  0+5
//var racer1 = new Racer(1, 5, 4); // 4-9  1+4
//var racer2 = new Racer(2, 7, 3); // 3-10 2+3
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
//var racers = racerGenerator.GenerateCombinations();

var results = new Dictionary<int, int>();

//for (var i = 0; i < 100; i++)
//{
    var raceLocations = racers.Select(r => new RacerLocation(r)).ToList();
    var raceGenerator = new RaceGenerator(raceLocations, 500, 10);
    var race = raceGenerator.Generate();

    race.Run();

    var x = race.Results;
    var first = race.Results.Positions.OrderBy(p => p.Tick).ThenByDescending(p => p.Remainder).First()!;
    if (results.ContainsKey(first.Racer.Id))
    {
        results[first.Racer.Id]++;
    }
    else
    {
        results[first.Racer.Id] = 0;
    }
//}

Console.WriteLine(results);
