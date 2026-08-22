using TrafficPenalty.Application.Abstractions.Services;
using TrafficPenalty.Application.Cqrs;

namespace TrafficPenalty.Application.Handlers.Auths.Commands;

public class LogoutCommandRequest : ICommand<bool>
{
}

public class LogoutCommandHandler : ICommandHandler<LogoutCommandRequest, bool>
{
    private readonly ISignInService _signInService;

    public LogoutCommandHandler(ISignInService signInService)
    {
        _signInService = signInService;
    }

    public async Task<bool> HandleAsync(LogoutCommandRequest request, CancellationToken cancellationToken)
    {
        await _signInService.SignOutAsync();
        return true;
    }
}
