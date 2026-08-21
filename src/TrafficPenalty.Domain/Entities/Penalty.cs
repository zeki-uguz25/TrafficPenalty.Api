using TrafficPenalty.Domain.Enums;

namespace TrafficPenalty.Domain.Entities;

public class Penalty
{
    public int Id { get; private set; }

    public int VehicleId { get; private set; }
    public Vehicle Vehicle { get; private set; } = null!;

    public decimal Amount { get; private set; }
    public DateTime PenaltyDate { get; private set; }
    public string Description { get; private set; } = null!;
    public string? Location { get; private set; }

    public PenaltyStatus Status { get; private set; }

    public string CreatedByUserId { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private readonly List<PenaltyApprovalHistory> _approvalHistories = new();
    public IReadOnlyCollection<PenaltyApprovalHistory> ApprovalHistories => _approvalHistories.AsReadOnly();

    private Penalty()
    {
        // EF Core için
    }

    public Penalty(int vehicleId, decimal amount, DateTime penaltyDate, string description, string createdByUserId, string? location = null)
    {
        if (vehicleId <= 0)
            throw new ArgumentException("Geçerli bir araç seçilmelidir.", nameof(vehicleId));

        if (amount <= 0)
            throw new ArgumentException("Ceza tutarı sıfırdan büyük olmalıdır.", nameof(amount));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Ceza açıklaması boş olamaz.", nameof(description));

        if (string.IsNullOrWhiteSpace(createdByUserId))
            throw new ArgumentException("Cezayı oluşturan kullanıcı belirtilmelidir.", nameof(createdByUserId));

        VehicleId = vehicleId;
        Amount = amount;
        PenaltyDate = penaltyDate;
        Description = description.Trim();
        Location = string.IsNullOrWhiteSpace(location) ? null : location.Trim();
        CreatedByUserId = createdByUserId;
        CreatedAt = DateTime.UtcNow;

        // PDF: "Yeni → Yönetici Onayı → Finans Onayı → Tamamlandı"
        // Kayıt oluşur oluşmaz Yönetici Onayı aşamasına düşer.
        Status = PenaltyStatus.YoneticiOnayinda;
    }

    /// <summary>
    /// Yetkili kullanıcı kendi aşamasındaki cezayı onaylar; kayıt bir sonraki aşamaya ilerler.
    /// </summary>
    public void Approve(string userId, string? description = null)
    {
        var previousStatus = Status;

        var nextStatus = previousStatus switch
        {
            PenaltyStatus.YoneticiOnayinda => PenaltyStatus.FinansOnayinda,
            PenaltyStatus.FinansOnayinda => PenaltyStatus.Tamamlandi,
            _ => throw new InvalidOperationException(
                $"'{previousStatus}' durumundaki bir ceza onaylanamaz.")
        };

        Status = nextStatus;
        UpdatedAt = DateTime.UtcNow;

        AddHistory(userId, ApprovalActionType.Onay, description, previousStatus, nextStatus);
    }

    /// <summary>
    /// Yetkili kullanıcı kendi aşamasındaki cezayı reddeder; ret nedeni zorunludur.
    /// </summary>
    public void Reject(string userId, string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Ret nedeni belirtilmelidir.", nameof(reason));

        var previousStatus = Status;

        if (previousStatus is not (PenaltyStatus.YoneticiOnayinda or PenaltyStatus.FinansOnayinda))
            throw new InvalidOperationException(
                $"'{previousStatus}' durumundaki bir ceza reddedilemez.");

        Status = PenaltyStatus.Reddedildi;
        UpdatedAt = DateTime.UtcNow;

        AddHistory(userId, ApprovalActionType.Ret, reason.Trim(), previousStatus, Status);
    }

    /// <summary>
    /// Reddedilmiş ya da tamamlanmış bir kaydı, hatalı sonuçlanan bir süreci düzeltmek amacıyla
    /// yalnızca Admin tarafından tekrar sürece sokar. Gerekçe zorunludur ve geçmişe işlenir.
    /// </summary>
    public void Reopen(string adminUserId, string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Yeniden açma nedeni belirtilmelidir.", nameof(reason));

        var previousStatus = Status;

        if (previousStatus is not (PenaltyStatus.Reddedildi or PenaltyStatus.Tamamlandi))
            throw new InvalidOperationException(
                $"'{previousStatus}' durumundaki bir ceza yeniden açılamaz.");

        // Yeniden açılan kayıt, ilk oluşturulduğundaki gibi tekrar Yönetici Onayı aşamasına düşer.
        Status = PenaltyStatus.YoneticiOnayinda;
        UpdatedAt = DateTime.UtcNow;

        AddHistory(adminUserId, ApprovalActionType.YenidenAcma, reason.Trim(), previousStatus, Status);
    }

    private void AddHistory(
        string userId,
        ApprovalActionType actionType,
        string? description,
        PenaltyStatus previousStatus,
        PenaltyStatus newStatus)
    {
        _approvalHistories.Add(new PenaltyApprovalHistory(
            Id, userId, actionType, description, previousStatus, newStatus));
    }
}
