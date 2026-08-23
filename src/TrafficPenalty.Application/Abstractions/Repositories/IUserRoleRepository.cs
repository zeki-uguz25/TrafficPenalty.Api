namespace TrafficPenalty.Application.Abstractions.Repositories;

public interface IUserRoleRepository
{
    Task<List<string>> GetPermissionCodesAsync(string userId, CancellationToken cancellationToken);

    /// <summary>
    /// Verilen kullanıcı Id'lerine karşılık gelen kullanıcı adlarını (UserName) sözlük olarak döner.
    /// Onay geçmişi gibi ekranlarda "işlemi yapan kullanıcı" bilgisini göstermek için kullanılır.
    /// </summary>
    Task<Dictionary<string, string>> GetUserNamesAsync(IEnumerable<string> userIds, CancellationToken cancellationToken);

    /// <summary>
    /// Sistemdeki tüm rolleri (Code, Name) döner. Rol seçim dropdown'ları için kullanılır.
    /// </summary>
    Task<List<(string Code, string Name)>> GetAllRolesAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Verilen Role Code'una karşılık gelen Role Id'sini döner, kod tanımlı değilse null.
    /// </summary>
    Task<int?> GetRoleIdByCodeAsync(string roleCode, CancellationToken cancellationToken);

    /// <summary>
    /// Verilen kullanıcı Id'lerine karşılık gelen rol adlarını (birden fazla role sahipse
    /// virgülle ayrılmış) sözlük olarak döner. Kullanıcılar listesinde rol sütunu için kullanılır.
    /// </summary>
    Task<Dictionary<string, string>> GetRoleNamesByUserIdsAsync(IEnumerable<string> userIds, CancellationToken cancellationToken);
}
