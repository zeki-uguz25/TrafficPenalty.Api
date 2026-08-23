using TrafficPenalty.Application.Abstractions.Services;
using TrafficPenalty.Application.Handlers.Profile.Commands;

namespace TrafficPenalty.Api.Common;

/// <summary>
/// Profilim sayfasındaki iki bağımsız formu (profil bilgisi + şifre değiştirme) tek View'a
/// taşıyan composite view model.
/// </summary>
public class ProfilePageViewModel
{
    public UserProfileDto Profile { get; set; } = null!;
    public UpdateProfileCommandRequest UpdateForm { get; set; } = null!;
    public ChangePasswordCommandRequest PasswordForm { get; set; } = new();
}
