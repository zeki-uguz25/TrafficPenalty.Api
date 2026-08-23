-- =====================================================================
-- Trafik Cezası Yönetim Modülü — Örnek Araç/Ceza Verisi (Seed)
-- =====================================================================
-- Bu script örnek Araç ve Ceza kayıtlarını, doğru durum geçişlerine
-- karşılık gelen Onay Geçmişi (PenaltyApprovalHistory) kayıtlarıyla
-- BİRLİKTE oluşturur. Rol/kullanıcı seed'i (Admin/Yönetici/Finans/
-- Görevli) uygulama ilk çalıştığında ClaimSeeder tarafından otomatik
-- yapılır; bu script SADECE iş verisini (Araç/Ceza) ekler.
--
-- Kullanım: Uygulamayı en az bir kez çalıştırıp migration'ların ve
-- kullanıcı seed'inin oluştuğundan emin olduktan sonra, bu script'i
-- veritabanına (SSMS / Azure Data Studio / sqlcmd) çalıştırın.
-- Script idempotent DEĞİLDİR — tekrar çalıştırırsanız kayıtları
-- yinelenmiş şekilde ekler; gerekirse önce mevcut test verisini
-- silin (bkz. script sonundaki "Temizlik" notu).
-- =====================================================================

SET NOCOUNT ON;

DECLARE @AdminUserId NVARCHAR(450) = (SELECT Id FROM AspNetUsers WHERE Email = 'admin@trafficpenalty.local');
DECLARE @YoneticiUserId NVARCHAR(450) = (SELECT Id FROM AspNetUsers WHERE Email = 'yonetici@trafficpenalty.local');
DECLARE @FinansUserId NVARCHAR(450) = (SELECT Id FROM AspNetUsers WHERE Email = 'finans@trafficpenalty.local');
DECLARE @GorevliUserId NVARCHAR(450) = (SELECT Id FROM AspNetUsers WHERE Email = 'gorevli@trafficpenalty.local');

IF @AdminUserId IS NULL OR @YoneticiUserId IS NULL OR @FinansUserId IS NULL OR @GorevliUserId IS NULL
BEGIN
    RAISERROR('Seed kullanıcıları (admin/yonetici/finans/gorevli) bulunamadı. Önce uygulamayı bir kez çalıştırıp ClaimSeeder''ın kullanıcıları oluşturmasını sağlayın.', 16, 1);
    RETURN;
END

-- ---------------------------------------------------------------------
-- 1) Araçlar (5 adet, farklı tiplerden)
-- ---------------------------------------------------------------------
INSERT INTO Vehicles (PlateNumber, VehicleType, Brand, Model, CreatedAt, UpdatedAt) VALUES
('34ABC123', 'Binek',       'Toyota',   'Corolla', '2026-01-10T09:00:00', NULL),
('06XYZ456', 'Cekici',      'Mercedes', 'Actros',  '2026-01-12T10:30:00', NULL),
('35DEF789', 'Dorse',       'Krone',    'SD',      '2026-01-15T11:15:00', NULL),
('16KLR321', 'KiralikArac', 'Renault',  'Clio',    '2026-02-01T08:45:00', NULL),
('42MNO654', 'Binek',       'Volkswagen','Passat', '2026-02-10T14:20:00', NULL);

DECLARE @Vehicle1 INT = (SELECT Id FROM Vehicles WHERE PlateNumber = '34ABC123');
DECLARE @Vehicle2 INT = (SELECT Id FROM Vehicles WHERE PlateNumber = '06XYZ456');
DECLARE @Vehicle3 INT = (SELECT Id FROM Vehicles WHERE PlateNumber = '35DEF789');
DECLARE @Vehicle4 INT = (SELECT Id FROM Vehicles WHERE PlateNumber = '16KLR321');
DECLARE @Vehicle5 INT = (SELECT Id FROM Vehicles WHERE PlateNumber = '42MNO654');

-- ---------------------------------------------------------------------
-- 2) Cezalar (8 adet) — her biri onay sürecinin farklı bir noktasında:
--    2x Yönetici Onayında (yeni oluşmuş, henüz işlem görmemiş)
--    2x Finans Onayında (Yönetici onayladı, Finans'ı bekliyor)
--    2x Tamamlandı/Onaylandı (Yönetici + Finans onayladı)
--    2x Reddedildi (biri Yönetici, biri Finans aşamasında reddedildi)
-- ---------------------------------------------------------------------
INSERT INTO Penalties (VehicleId, Amount, PenaltyDate, Description, Location, Status, CreatedByUserId, CreatedAt, UpdatedAt) VALUES
(@Vehicle1, 500.00,  '2026-08-01', 'Hız sınırı ihlali',              'İstanbul, E-5',        'YoneticiOnayinda', @GorevliUserId, '2026-08-01T09:00:00', NULL),
(@Vehicle2, 750.00,  '2026-08-03', 'Kırmızı ışık ihlali',            'Ankara, Kızılay',       'YoneticiOnayinda', @GorevliUserId, '2026-08-03T10:00:00', NULL),
(@Vehicle3, 1200.00, '2026-07-20', 'Yüklü ağırlık aşımı',            'İzmir, Çiğli',          'FinansOnayinda',   @GorevliUserId, '2026-07-20T08:30:00', '2026-07-22T09:15:00'),
(@Vehicle4, 300.00,  '2026-07-25', 'Park ihlali',                    'Bursa, Nilüfer',        'FinansOnayinda',   @GorevliUserId, '2026-07-25T13:00:00', '2026-07-27T10:00:00'),
(@Vehicle5, 400.00,  '2026-06-15', 'Şerit ihlali',                   'İstanbul, TEM',         'Tamamlandi',       @GorevliUserId, '2026-06-15T11:00:00', '2026-06-20T14:30:00'),
(@Vehicle1, 950.00,  '2026-06-05', 'Emniyet kemeri kullanılmaması',  'İzmir, Bornova',        'Tamamlandi',       @GorevliUserId, '2026-06-05T09:20:00', '2026-06-10T16:00:00'),
(@Vehicle2, 600.00,  '2026-05-28', 'Muayenesiz araç kullanımı',      'Ankara, Çankaya',       'Reddedildi',       @GorevliUserId, '2026-05-28T10:10:00', '2026-05-29T11:00:00'),
(@Vehicle3, 1100.00, '2026-05-10', 'Egzoz gazı emisyon sınır aşımı', 'Bursa, Osmangazi',      'Reddedildi',       @GorevliUserId, '2026-05-10T08:00:00', '2026-05-14T15:45:00');

DECLARE @Penalty1 INT = (SELECT Id FROM Penalties WHERE VehicleId = @Vehicle1 AND Amount = 500.00 AND PenaltyDate = '2026-08-01');
DECLARE @Penalty2 INT = (SELECT Id FROM Penalties WHERE VehicleId = @Vehicle2 AND Amount = 750.00 AND PenaltyDate = '2026-08-03');
DECLARE @Penalty3 INT = (SELECT Id FROM Penalties WHERE VehicleId = @Vehicle3 AND Amount = 1200.00 AND PenaltyDate = '2026-07-20');
DECLARE @Penalty4 INT = (SELECT Id FROM Penalties WHERE VehicleId = @Vehicle4 AND Amount = 300.00 AND PenaltyDate = '2026-07-25');
DECLARE @Penalty5 INT = (SELECT Id FROM Penalties WHERE VehicleId = @Vehicle5 AND Amount = 400.00 AND PenaltyDate = '2026-06-15');
DECLARE @Penalty6 INT = (SELECT Id FROM Penalties WHERE VehicleId = @Vehicle1 AND Amount = 950.00 AND PenaltyDate = '2026-06-05');
DECLARE @Penalty7 INT = (SELECT Id FROM Penalties WHERE VehicleId = @Vehicle2 AND Amount = 600.00 AND PenaltyDate = '2026-05-28');
DECLARE @Penalty8 INT = (SELECT Id FROM Penalties WHERE VehicleId = @Vehicle3 AND Amount = 1100.00 AND PenaltyDate = '2026-05-10');

-- ---------------------------------------------------------------------
-- 3) Onay Geçmişi — her cezanın mevcut durumuna kadar geçirdiği TÜM
--    adımlar kaydedilir (Penalty1/2 için Yönetici Onayında olduğundan
--    henüz hiç işlem yok, geçmiş boş kalır — bu doğru davranıştır).
-- ---------------------------------------------------------------------

-- Penalty3: Yönetici onayladı → şu an Finans Onayında
INSERT INTO PenaltyApprovalHistories (PenaltyId, ActionByUserId, ActionDate, ActionType, Description, PreviousStatus, NewStatus) VALUES
(@Penalty3, @YoneticiUserId, '2026-07-22T09:15:00', 'Onay', 'Belgeler uygun.', 'YoneticiOnayinda', 'FinansOnayinda');

-- Penalty4: Yönetici onayladı → şu an Finans Onayında
INSERT INTO PenaltyApprovalHistories (PenaltyId, ActionByUserId, ActionDate, ActionType, Description, PreviousStatus, NewStatus) VALUES
(@Penalty4, @YoneticiUserId, '2026-07-27T10:00:00', 'Onay', NULL, 'YoneticiOnayinda', 'FinansOnayinda');

-- Penalty5: Yönetici onayladı → Finans onayladı → Tamamlandı
INSERT INTO PenaltyApprovalHistories (PenaltyId, ActionByUserId, ActionDate, ActionType, Description, PreviousStatus, NewStatus) VALUES
(@Penalty5, @YoneticiUserId, '2026-06-17T10:00:00', 'Onay', NULL, 'YoneticiOnayinda', 'FinansOnayinda'),
(@Penalty5, @FinansUserId,   '2026-06-20T14:30:00', 'Onay', 'Ödeme planına eklendi.', 'FinansOnayinda', 'Tamamlandi');

-- Penalty6: Yönetici onayladı → Finans onayladı → Tamamlandı
INSERT INTO PenaltyApprovalHistories (PenaltyId, ActionByUserId, ActionDate, ActionType, Description, PreviousStatus, NewStatus) VALUES
(@Penalty6, @YoneticiUserId, '2026-06-07T09:00:00', 'Onay', NULL, 'YoneticiOnayinda', 'FinansOnayinda'),
(@Penalty6, @FinansUserId,   '2026-06-10T16:00:00', 'Onay', NULL, 'FinansOnayinda', 'Tamamlandi');

-- Penalty7: Yönetici aşamasında reddedildi
INSERT INTO PenaltyApprovalHistories (PenaltyId, ActionByUserId, ActionDate, ActionType, Description, PreviousStatus, NewStatus) VALUES
(@Penalty7, @YoneticiUserId, '2026-05-29T11:00:00', 'Ret', 'Muayene belgesi ibraz edildi, ceza hatalı kesilmiş.', 'YoneticiOnayinda', 'Reddedildi');

-- Penalty8: Yönetici onayladı → Finans aşamasında reddedildi
INSERT INTO PenaltyApprovalHistories (PenaltyId, ActionByUserId, ActionDate, ActionType, Description, PreviousStatus, NewStatus) VALUES
(@Penalty8, @YoneticiUserId, '2026-05-12T09:30:00', 'Onay', NULL, 'YoneticiOnayinda', 'FinansOnayinda'),
(@Penalty8, @FinansUserId,   '2026-05-14T15:45:00', 'Ret', 'Emisyon raporu geçersiz, yeniden inceleme gerekiyor.', 'FinansOnayinda', 'Reddedildi');

PRINT 'Seed tamamlandı: 5 araç, 8 ceza, ilgili onay geçmişi kayıtlarıyla birlikte eklendi.';

-- =====================================================================
-- Temizlik (gerekirse, script'i tekrar çalıştırmadan önce):
-- DELETE FROM PenaltyApprovalHistories;
-- DELETE FROM Penalties;
-- DELETE FROM Vehicles;
-- =====================================================================
