using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using SignalRChat.Hubs;

namespace Sim.Games.Web.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly IHubContext<SampleHub> _sampleHub;

    public IndexModel(ILogger<IndexModel> logger, IHubContext<SampleHub> sampleHub)
    {
        _logger = logger;
        _sampleHub = sampleHub;
    }

    public void OnGet(CancellationToken cancellationToken = default)
    {
        // https://learn.microsoft.com/en-us/aspnet/core/signalr/hubcontext?view=aspnetcore-8.0
        _sampleHub.Clients.All.SendAsync("", "userid", "message", cancellationToken);
    }
}
