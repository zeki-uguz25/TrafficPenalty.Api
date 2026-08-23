using FluentValidation;
using TrafficPenalty.Application.Abstractions.Services;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Application.Resources;

namespace TrafficPenalty.Application.Handlers.Profile.Commands;

public class ChangePasswordCommandRequestValidator : AbstractValidator<ChangePasswordCommandRequest>
{
    public ChangePasswordCommandRequestValidator()
    {
        RuleFor(x => x.CurrentPassword).NotEmpty();
        RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(6);
        RuleFor(x => x.ConfirmNewPassword)
            .Equal(x => x.NewPassword)
            .WithMessage(ApplicationResources.PasswordConfirmationMismatch);
    }
}

public class ChangePasswordCommandRequest : ICommand<bool>
{
    public string CurrentPassword { get; set; } = null!;
    public string NewPassword { get; set; } = null!;
    public string ConfirmNewPassword { get; set; } = null!;
}

public class ChangePasswordCommandHandler : ICommandHandler<ChangePasswordCommandRequest, bool>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IUserManagementService _userManagementService;
    private readonly ISignInService _signInService;

    public ChangePasswordCommandHandler(
        ICurrentUserService currentUserService,
        IUserManagementService userManagementService,
        ISignInService signInService)
    {
        _currentUserService = currentUserService;
        _userManagementService = userManagementService;
        _signInService = signInService;
    }

    public async Task<bool> HandleAsync(ChangePasswordCommandRequest request, CancellationToken cancellationToken)
    {
        await new ChangePasswordCommandRequestValidator().ValidateAndThrowAsync(request, cancellationToken);

        var userId = _currentUserService.GetUserId();

        await _userManagementService.ChangePasswordAsync(userId, request.CurrentPassword, request.NewPassword, cancellationToken);

        // Identity şifre değişince SecurityStamp'i günceller; cookie'yi de yenileyerek
        // kullanıcının oturumdan atılmasını önlüyoruz.
        await _signInService.RefreshClaimsAsync(userId);

        return true;
    }
}
