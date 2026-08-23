using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Application.Handlers.Dashboard.Queries;

namespace TrafficPenalty.Api.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ISender _sender;

    public HomeController(ISender sender)
    {
        _sender = sender;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var summary = await _sender.SendAsync(new GetDashboardSummaryQueryRequest(), cancellationToken);
        return View(summary);
    }

    [AllowAnonymous]
    public IActionResult Error()
    {
        return View();
    }
}
