using Microsoft.Extensions.DependencyInjection;
using TrafficPenalty.Application.Abstractions.Repositories;
using TrafficPenalty.Application.Abstractions.Services;
using TrafficPenalty.Application.Common.Paging;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Application.Handlers.Auths.Commands;
using TrafficPenalty.Application.Handlers.Auths.Queries;
using TrafficPenalty.Application.Handlers.Dashboard.Queries;
using TrafficPenalty.Application.Handlers.Penalties.Commands;
using TrafficPenalty.Application.Handlers.Penalties.Queries;
using TrafficPenalty.Application.Handlers.Profile.Commands;
using TrafficPenalty.Application.Handlers.Profile.Queries;
using TrafficPenalty.Application.Handlers.Users.Commands;
using TrafficPenalty.Application.Handlers.Users.Queries;
using TrafficPenalty.Application.Handlers.Vehicles.Commands;
using TrafficPenalty.Application.Handlers.Vehicles.Queries;
using TrafficPenalty.Infrastructure.Repositories;
using TrafficPenalty.Infrastructure.Services;

namespace TrafficPenalty.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ISignInService, SignInService>();
        services.AddScoped<IUserManagementService, UserManagementService>();

        services.AddScoped<IVehicleRepository, VehicleRepository>();
        services.AddScoped<IPenaltyRepository, PenaltyRepository>();
        services.AddScoped<IUserRoleRepository, UserRoleRepository>();

        services.AddScoped<ISender, Sender>();

        services.AddScoped<ICommandHandler<LoginCommandRequest, bool>, LoginCommandHandler>();
        services.AddScoped<ICommandHandler<LogoutCommandRequest, bool>, LogoutCommandHandler>();
        services.AddScoped<IQueryHandler<GetUserPermissionsQueryRequest, List<string>>, GetUserPermissionsQueryHandler>();

        services.AddScoped<ICommandHandler<CreateVehicleCommandRequest, int>, CreateVehicleCommandHandler>();
        services.AddScoped<ICommandHandler<UpdateVehicleCommandRequest, bool>, UpdateVehicleCommandHandler>();
        services.AddScoped<ICommandHandler<DeleteVehicleCommandRequest, bool>, DeleteVehicleCommandHandler>();
        services.AddScoped<IQueryHandler<GetVehiclesQueryRequest, PageResult<GetVehiclesQueryResponse>>, GetVehiclesQueryHandler>();
        services.AddScoped<IQueryHandler<GetVehicleDetailQueryRequest, GetVehicleDetailQueryResponse?>, GetVehicleDetailQueryHandler>();

        services.AddScoped<ICommandHandler<CreatePenaltyCommandRequest, int>, CreatePenaltyCommandHandler>();
        services.AddScoped<ICommandHandler<UpdatePenaltyCommandRequest, bool>, UpdatePenaltyCommandHandler>();
        services.AddScoped<ICommandHandler<ApprovePenaltyCommandRequest, bool>, ApprovePenaltyCommandHandler>();
        services.AddScoped<ICommandHandler<RejectPenaltyCommandRequest, bool>, RejectPenaltyCommandHandler>();
        services.AddScoped<ICommandHandler<ReopenPenaltyCommandRequest, bool>, ReopenPenaltyCommandHandler>();
        services.AddScoped<ICommandHandler<DeletePenaltyCommandRequest, bool>, DeletePenaltyCommandHandler>();
        services.AddScoped<IQueryHandler<GetPenaltiesQueryRequest, PageResult<GetPenaltiesQueryResponse>>, GetPenaltiesQueryHandler>();
        services.AddScoped<IQueryHandler<GetPenaltyDetailQueryRequest, GetPenaltyDetailQueryResponse?>, GetPenaltyDetailQueryHandler>();

        services.AddScoped<IQueryHandler<GetDashboardSummaryQueryRequest, GetDashboardSummaryQueryResponse>, GetDashboardSummaryQueryHandler>();

        services.AddScoped<ICommandHandler<CreateUserCommandRequest, string>, CreateUserCommandHandler>();
        services.AddScoped<IQueryHandler<GetUsersQueryRequest, List<GetUsersQueryResponse>>, GetUsersQueryHandler>();

        services.AddScoped<ICommandHandler<UpdateProfileCommandRequest, bool>, UpdateProfileCommandHandler>();
        services.AddScoped<ICommandHandler<ChangePasswordCommandRequest, bool>, ChangePasswordCommandHandler>();
        services.AddScoped<IQueryHandler<GetProfileQueryRequest, UserProfileDto>, GetProfileQueryHandler>();

        return services;
    }
}
