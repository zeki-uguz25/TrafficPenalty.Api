using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using TrafficPenalty.Application.Abstractions.Repositories;
using TrafficPenalty.Application.Abstractions.Services;
using TrafficPenalty.Application.Common;
using TrafficPenalty.Application.Resources;
using TrafficPenalty.Persistence.Identity;

namespace TrafficPenalty.Infrastructure.Services;

public class SignInService : ISignInService
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly IUserRoleRepository _userRoleRepository;

    public SignInService(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        IUserRoleRepository userRoleRepository)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _userRoleRepository = userRoleRepository;
    }

    public async Task<PasswordSignInResult> PasswordSignInAsync(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
            return new PasswordSignInResult { Succeeded = false, ErrorMessage = ApplicationResources.InvalidCredentials };

        var passwordValid = await _userManager.CheckPasswordAsync(user, password);
        if (!passwordValid)
            return new PasswordSignInResult { Succeeded = false, ErrorMessage = ApplicationResources.InvalidCredentials };

        var claims = await BuildClaimsAsync(user);
        await _signInManager.SignInWithClaimsAsync(user, isPersistent: false, additionalClaims: claims);

        return new PasswordSignInResult { Succeeded = true, UserId = user.Id };
    }

    public async Task SignOutAsync()
    {
        await _signInManager.SignOutAsync();
    }

    public async Task RefreshClaimsAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return;

        var claims = await BuildClaimsAsync(user);
        await _signInManager.SignInWithClaimsAsync(user, isPersistent: false, additionalClaims: claims);
    }

    private async Task<List<Claim>> BuildClaimsAsync(User user)
    {
        var permissionCodes = await _userRoleRepository.GetPermissionCodesAsync(user.Id, CancellationToken.None);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.UserName ?? $"{user.FirstName} {user.LastName}".Trim()),
            new(ClaimTypes.Email, user.Email ?? string.Empty)
        };
        claims.AddRange(permissionCodes.Select(code => new Claim(PermissionClaimTypes.Permission, code)));

        return claims;
    }
}
