namespace TrafficPenalty.Application.Cqrs;

/// <summary>
/// Sistemde bir değişiklik yapan (create/update/approve/reject vb.) her istek bu arayüzü uygular.
/// </summary>
public interface ICommand<TResponse>
{
}
