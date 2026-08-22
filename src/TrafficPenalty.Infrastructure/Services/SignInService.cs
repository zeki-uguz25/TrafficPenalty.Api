using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using TrafficPenalty.Application.Abstractions.Repositories;
using TrafficPenalty.Application.Abstractions.Services;
using TrafficPenalty.Persistence.Identity;

namespace TrafficPenalty.Infrastructure.Services;

public class SignInService : ISignInService
{
    private const string PermissionClaimType = "permission";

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
            return new PasswordSignInResult { Succeeded = false, ErrorMessage = "E-posta veya şifre hatalı." };

        var passwordValid = await _userManager.CheckPasswordAsync(user, password);
        if (!passwordValid)
            return new PasswordSignInResult { Succeeded = false, ErrorMessage = "E-posta veya şifre hatalı." };

        var permissionCodes = await _userRoleRepository.GetPermissionCodesAsync(user.Id, CancellationToken.None);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}".Trim()),
            new(ClaimTypes.Email, user.Email ?? string.Empty)
        };
        claims.AddRange(permissionCodes.Select(code => new Claim(PermissionClaimType, code)));

        await _signInManager.SignInWithClaimsAsync(user, isPersistent: false, additionalClaims: claims);

        return new PasswordSignInResult { Succeeded = true, UserId = user.Id };
    }

    public async Task SignOutAsync()
    {
        await _signInManager.SignOutAsync();
    }
}
