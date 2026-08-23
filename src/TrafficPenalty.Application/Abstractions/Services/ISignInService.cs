namespace TrafficPenalty.Application.Abstractions.Services;

/// <summary>
/// Kullanıcı adı/şifre doğrulama ve cookie'ye oturum (claim) yazma işlemlerini soyutlar.
/// Identity'nin SignInManager/UserManager'ına bağımlı olduğu için implementasyonu
/// Infrastructure katmanında yer alır.
/// </summary>
public interface ISignInService
{
    Task<PasswordSignInResult> PasswordSignInAsync(string email, string password);
    Task SignOutAsync();

    /// <summary>
    /// Zaten kimliği doğrulanmış kullanıcının cookie'sindeki claim'leri (kullanıcı adı, e-posta,
    /// izinler) DB'deki güncel bilgiyle yeniden kurar. Profil bilgisi/şifre değişikliği sonrası
    /// kullanıcı dışarı atılmadan oturumun güncel kalması için kullanılır.
    /// </summary>
    Task RefreshClaimsAsync(string userId);
}

public class PasswordSignInResult
{
    public bool Succeeded { get; set; }
    public string? UserId { get; set; }
    public string? ErrorMessage { get; set; }
}
