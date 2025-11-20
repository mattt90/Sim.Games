using Microsoft.EntityFrameworkCore;
using Microsoft.Net.Http.Headers;
using SignalRChat.Hubs;
using Sim.Games.Data.Entities;
using Sim.Games.Data.Models;
using Sim.Games.Racing;
using Sim.Games.Web;
using Sim.Games.Web.Extensions;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddSignalR();

builder.Services.AddDbContext<GameDbContext>(options => 
{
    options.UseSqlite(
    //options.UseNpgsql(
        builder.Configuration.GetConnectionString("Database"),
        m => m.MigrationsAssembly(typeof(Constants).Assembly.FullName));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

//app.UseAuthorization();

app.MapRazorPages();
app.MapHub<SampleHub>("/sampleHub");

app.MapGet("/sse", async (HttpContext ctx, CancellationToken ct) =>
{
    string GetGameData(EventState state)
    {

        var t = JsonSerializer.Serialize(state.Data);
        var raceGameData = state.Data as RaceGameData;
        if (raceGameData != null)
        {
            //TODO: make this more tenable | maybe override ToString()
            return JsonSerializer.Serialize(raceGameData);
        }

        return JsonSerializer.Serialize(state.Data);
    }

    var eventGenerator = new EventGenerator();
    ctx.Response.Headers.TryAdd("Content-Type", "text/event-stream");

    while (!ct.IsCancellationRequested)
    {
        //var item = await service.WaitForNewItem();
        var eventState = eventGenerator.NextMove();
        await Task.Delay(eventState.DelayMilliseconds);

        var data = JsonSerializer.Serialize(eventState);
        //Console.WriteLine(x);

        // await ctx.Response.WriteAsync($"event: data\n");
        //var data = GetGameData(eventState);

        await ctx.Response.WriteAsync($"data: {data}\n\n");
        //await JsonSerializer.SerializeAsync(ctx.Response.Body, e);
        //await ctx.Response.WriteAsync($"\n\n");
        await ctx.Response.Body.FlushAsync();
    }
});

app.MapEndpoints<Location>();
app.MapEndpoints<TeamName>();
app.MapEndpoints<Player>();

//app.MapPost("/location", async (Location location, GameDbContext context) =>
//{
//    await context.Locations.AddAsync(location);
//    await context.SaveChangesAsync();
//    return Results.Created($"/location/{location.Id}", location);
//});

app.Run();
