namespace TrafficPenalty.Application.Abstractions.Services;

/// <summary>
/// Identity (UserManager) katmanını Application'dan gizleyen soyutlama. Sadece DTO'lar geçer;
/// Persistence.Identity.User tipi Application/Api katmanlarına hiç sızmaz.
/// </summary>
public interface IUserManagementService
{
    Task<List<UserListItemDto>> GetUsersAsync(CancellationToken cancellationToken);
    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken);
    Task<bool> UserNameExistsAsync(string userName, CancellationToken cancellationToken);

    /// <summary>
    /// Identity kullanıcısını oluşturur ve aynı işlemde (tek transaction) verilen role atar.
    /// </summary>
    Task<string> CreateUserAsync(CreateUserDto dto, CancellationToken cancellationToken);

    Task<UserProfileDto?> GetProfileAsync(string userId, CancellationToken cancellationToken);

    /// <summary>
    /// Giriş yapan kullanıcının kendi kullanıcı adı/e-postasını günceller.
    /// </summary>
    Task UpdateProfileAsync(string userId, string userName, string email, CancellationToken cancellationToken);

    /// <summary>
    /// Mevcut şifreyi doğrulayıp yeni şifreyi ayarlar (Identity ChangePasswordAsync).
    /// </summary>
    Task ChangePasswordAsync(string userId, string currentPassword, string newPassword, CancellationToken cancellationToken);
}

public class UserListItemDto
{
    public string Id { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string UserName { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
}

public class CreateUserDto
{
    public string Email { get; set; } = null!;
    public string UserName { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Password { get; set; } = null!;
    public int RoleId { get; set; }
}

public class UserProfileDto
{
    public string Id { get; set; } = null!;
    public string UserName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
}
