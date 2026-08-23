using FluentValidation;
using TrafficPenalty.Application.Abstractions.Services;
using TrafficPenalty.Application.Common;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Application.Resources;

namespace TrafficPenalty.Application.Handlers.Profile.Commands;

public class UpdateProfileCommandRequestValidator : AbstractValidator<UpdateProfileCommandRequest>
{
    public UpdateProfileCommandRequestValidator()
    {
        RuleFor(x => x.UserName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
    }
}

public class UpdateProfileCommandRequest : ICommand<bool>
{
    public string UserName { get; set; } = null!;
    public string Email { get; set; } = null!;
}

public class UpdateProfileCommandHandler : ICommandHandler<UpdateProfileCommandRequest, bool>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IUserManagementService _userManagementService;
    private readonly ISignInService _signInService;

    public UpdateProfileCommandHandler(
        ICurrentUserService currentUserService,
        IUserManagementService userManagementService,
        ISignInService signInService)
    {
        _currentUserService = currentUserService;
        _userManagementService = userManagementService;
        _signInService = signInService;
    }

    public async Task<bool> HandleAsync(UpdateProfileCommandRequest request, CancellationToken cancellationToken)
    {
        await new UpdateProfileCommandRequestValidator().ValidateAndThrowAsync(request, cancellationToken);

        var userId = _currentUserService.GetUserId();

        var profile = await _userManagementService.GetProfileAsync(userId, cancellationToken)
            ?? throw new KeyNotFoundException(ApplicationResources.UserNotFound);

        var userName = request.UserName.Trim();
        var email = request.Email.Trim();

        if (!string.Equals(profile.UserName, userName, StringComparison.OrdinalIgnoreCase))
        {
            var userNameExists = await _userManagementService.UserNameExistsAsync(userName, cancellationToken);
            userNameExists.IfTrueThrow(new ValidationException(ApplicationResources.UserNameAlreadyExists));
        }

        if (!string.Equals(profile.Email, email, StringComparison.OrdinalIgnoreCase))
        {
            var emailExists = await _userManagementService.EmailExistsAsync(email, cancellationToken);
            emailExists.IfTrueThrow(new ValidationException(ApplicationResources.EmailAlreadyExists));
        }

        await _userManagementService.UpdateProfileAsync(userId, userName, email, cancellationToken);

        // Cookie'deki claim'ler (Name/Email) yeni bilgiyle yenilenir; aksi halde kullanıcı bir
        // sonraki girişe kadar eski adı görmeye devam eder.
        await _signInService.RefreshClaimsAsync(userId);

        return true;
    }
}
