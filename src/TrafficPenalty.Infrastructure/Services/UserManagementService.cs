using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TrafficPenalty.Application.Abstractions.Services;
using TrafficPenalty.Application.Resources;
using TrafficPenalty.Domain.Entities;
using TrafficPenalty.Persistence;
using TrafficPenalty.Persistence.Identity;

namespace TrafficPenalty.Infrastructure.Services;

public class UserManagementService : IUserManagementService
{
    private readonly UserManager<User> _userManager;
    private readonly AppDbContext _dbContext;

    public UserManagementService(UserManager<User> userManager, AppDbContext dbContext)
    {
        _userManager = userManager;
        _dbContext = dbContext;
    }

    public Task<List<UserListItemDto>> GetUsersAsync(CancellationToken cancellationToken)
    {
        return _dbContext.Users
            .OrderBy(u => u.UserName)
            .Select(u => new UserListItemDto
            {
                Id = u.Id,
                Email = u.Email ?? string.Empty,
                UserName = u.UserName ?? string.Empty,
                FirstName = u.FirstName,
                LastName = u.LastName
            })
            .ToListAsync(cancellationToken);
    }

    public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken) =>
        _dbContext.Users.AnyAsync(u => u.Email == email, cancellationToken);

    public Task<bool> UserNameExistsAsync(string userName, CancellationToken cancellationToken) =>
        _dbContext.Users.AnyAsync(u => u.UserName == userName, cancellationToken);

    public async Task<string> CreateUserAsync(CreateUserDto dto, CancellationToken cancellationToken)
    {
        var user = new User
        {
            UserName = dto.UserName,
            Email = dto.Email,
            EmailConfirmed = true,
            FirstName = dto.FirstName,
            LastName = dto.LastName
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new ValidationException(string.Format(ApplicationResources.UserCreationFailed, dto.Email, errors));
        }

        _dbContext.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = dto.RoleId });
        await _dbContext.SaveChangesAsync(cancellationToken);

        return user.Id;
    }

    public Task<UserProfileDto?> GetProfileAsync(string userId, CancellationToken cancellationToken)
    {
        return _dbContext.Users
            .Where(u => u.Id == userId)
            .Select(u => new UserProfileDto
            {
                Id = u.Id,
                UserName = u.UserName ?? string.Empty,
                Email = u.Email ?? string.Empty,
                FirstName = u.FirstName,
                LastName = u.LastName
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task UpdateProfileAsync(string userId, string userName, string email, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new ValidationException(ApplicationResources.UserNotFound);

        user.UserName = userName;
        user.Email = email;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new ValidationException(string.Format(ApplicationResources.ProfileUpdateFailed, errors));
        }
    }

    public async Task ChangePasswordAsync(string userId, string currentPassword, string newPassword, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new ValidationException(ApplicationResources.UserNotFound);

        var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new ValidationException(string.Format(ApplicationResources.ProfileUpdateFailed, errors));
        }
    }
}
