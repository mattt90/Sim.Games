using Football.Sim;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false);

builder.Services
    .AddOptions<StatsRandomizerOptions>()
    .Bind(builder.Configuration.GetSection("StatsRandomizer"));

builder.Services
    .AddOptions<TeamOptions>()
    .Bind(builder.Configuration.GetSection("TeamOptions"));

//builder.Services.AddTransient<ILeagueGenerator, NflGenerator>();
builder.Services.AddTransient<ITieBreakerResolver, TieBreakerResolver>();
builder.Services.AddTransient<ILeagueGeneratorFactory, LeagueGeneratorFactory>();
builder.Services.AddTransient<IPlayerGenerator, PlayerGenerator>();
builder.Services.AddTransient<IPlayoffGenerator, PlayoffGenerator>();
builder.Services.AddTransient<ISeasonGenerator, SeasonGenerator>();
builder.Services.AddTransient<ITeamBuilder, TeamBuilder>();
builder.Services.AddTransient<IGamePlaySimulation, GamePlaySimulation>();

using var host = builder.Build();

await host.StartAsync();

Console.ForegroundColor = ConsoleColor.White;
Console.WriteLine("Starting League!");

//var leagueGenerator = host.Services.GetRequiredService<ILeagueGenerator>();
//var playerGenerator = host.Services.GetRequiredService<IPlayerGenerator>();
//var playoffGenerator = host.Services.GetRequiredService<IPlayoffGenerator>();
//var seasonGenerator = host.Services.GetRequiredService<ISeasonGenerator>();
//var teamBuilder = host.Services.GetRequiredService<ITeamBuilder>();
var gamePlaySimulation = host.Services.GetRequiredService<IGamePlaySimulation>();

await gamePlaySimulation.PlayGameLoopAsync();

await host.StopAsync();