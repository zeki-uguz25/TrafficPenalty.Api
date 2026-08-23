namespace TrafficPenalty.Application.Abstractions.Repositories;

public interface IUserRoleRepository
{
    Task<List<string>> GetPermissionCodesAsync(string userId, CancellationToken cancellationToken);

    /// <summary>
    /// Verilen kullanıcı Id'lerine karşılık gelen kullanıcı adlarını (UserName) sözlük olarak döner.
    /// Onay geçmişi gibi ekranlarda "işlemi yapan kullanıcı" bilgisini göstermek için kullanılır.
    /// </summary>
    Task<Dictionary<string, string>> GetUserNamesAsync(IEnumerable<string> userIds, CancellationToken cancellationToken);
}
