namespace TrafficPenalty.Application.Abstractions.Services;

/// <summary>
/// DbContext'i sarmalayan ince bir kaydetme soyutlaması. Her Command Handler, entity
/// değişikliklerini yaptıktan sonra işlemin sonunda açıkça SaveAsync çağırır.
/// </summary>
public interface IUnitOfWork
{
    Task SaveAsync(CancellationToken cancellationToken = default);
}
