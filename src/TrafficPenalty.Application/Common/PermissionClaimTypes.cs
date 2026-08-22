namespace TrafficPenalty.Application.Common;

/// <summary>
/// Yetkilendirme claim'lerinin tip adlarını tek bir yerde toplar. Login sırasında kullanıcının
/// izin kodları bu claim type ile cookie'ye eklenir (SignInService), PermissionAttribute ve
/// view'lardaki User.HasClaim çağrıları da bu sabiti kullanır.
/// </summary>
public static class PermissionClaimTypes
{
    public const string Permission = "permission";
}
