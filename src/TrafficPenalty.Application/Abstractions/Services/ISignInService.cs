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
}

public class PasswordSignInResult
{
    public bool Succeeded { get; set; }
    public string? UserId { get; set; }
    public string? ErrorMessage { get; set; }
}
