using FluentValidation;
using TrafficPenalty.Application.Abstractions.Repositories;
using TrafficPenalty.Application.Abstractions.Services;
using TrafficPenalty.Application.Common;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Application.Resources;

namespace TrafficPenalty.Application.Handlers.Users.Commands;

public class CreateUserCommandRequestValidator : AbstractValidator<CreateUserCommandRequest>
{
    public CreateUserCommandRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.UserName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
        RuleFor(x => x.RoleCode).NotEmpty();
    }
}

public class CreateUserCommandRequest : ICommand<string>
{
    public string Email { get; set; } = null!;
    public string UserName { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string RoleCode { get; set; } = null!;
}

public class CreateUserCommandHandler : ICommandHandler<CreateUserCommandRequest, string>
{
    private readonly IUserManagementService _userManagementService;
    private readonly IUserRoleRepository _userRoleRepository;

    public CreateUserCommandHandler(IUserManagementService userManagementService, IUserRoleRepository userRoleRepository)
    {
        _userManagementService = userManagementService;
        _userRoleRepository = userRoleRepository;
    }

    public async Task<string> HandleAsync(CreateUserCommandRequest request, CancellationToken cancellationToken)
    {
        await new CreateUserCommandRequestValidator().ValidateAndThrowAsync(request, cancellationToken);

        var emailExists = await _userManagementService.EmailExistsAsync(request.Email, cancellationToken);
        emailExists.IfTrueThrow(new ValidationException(ApplicationResources.EmailAlreadyExists));

        var userNameExists = await _userManagementService.UserNameExistsAsync(request.UserName, cancellationToken);
        userNameExists.IfTrueThrow(new ValidationException(ApplicationResources.UserNameAlreadyExists));

        var roleId = await _userRoleRepository.GetRoleIdByCodeAsync(request.RoleCode, cancellationToken)
            ?? throw new ValidationException(ApplicationResources.RoleNotFound);

        var userId = await _userManagementService.CreateUserAsync(new CreateUserDto
        {
            Email = request.Email.Trim(),
            UserName = request.UserName.Trim(),
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Password = request.Password,
            RoleId = roleId
        }, cancellationToken);

        return userId;
    }
}
