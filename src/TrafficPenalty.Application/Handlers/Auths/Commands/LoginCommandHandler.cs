using FluentValidation;
using TrafficPenalty.Application.Abstractions.Services;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Application.Resources;

namespace TrafficPenalty.Application.Handlers.Auths.Commands;

public class LoginCommandRequestValidator : AbstractValidator<LoginCommandRequest>
{
    public LoginCommandRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public class LoginCommandRequest : ICommand<bool>
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}

public class LoginCommandHandler : ICommandHandler<LoginCommandRequest, bool>
{
    private readonly ISignInService _signInService;

    public LoginCommandHandler(ISignInService signInService)
    {
        _signInService = signInService;
    }

    public async Task<bool> HandleAsync(LoginCommandRequest request, CancellationToken cancellationToken)
    {
        await new LoginCommandRequestValidator().ValidateAndThrowAsync(request, cancellationToken);

        var result = await _signInService.PasswordSignInAsync(request.Email, request.Password);

        if (!result.Succeeded)
            throw new ValidationException(result.ErrorMessage ?? ApplicationResources.InvalidCredentials);

        return true;
    }
}
