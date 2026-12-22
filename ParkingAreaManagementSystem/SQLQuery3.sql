-- 1. Hiç aboneliği olmayan 4 yeni normal araç ekle
INSERT INTO Vehicles (LicensePlate, OwnerName, PhoneNumber, VehicleType)
VALUES
    ('01 KLM 44', 'Ahmet Demir',   '0532 111 22 33', 'Otomobil'),
    ('34 BJK 19', 'Zeynep Kaya',   '0533 222 33 44', 'Otomobil'),
    ('06 ANK 06', 'Mehmet Yılmaz', '0535 333 44 55', 'SUV'),
    ('35 IZM 35', 'Selin Arslan',  '0536 444 55 66', 'Otomobil');

-- 2. Bu 4 abonesiz aracın bugünkü ücretli giriş/çıkış kayıtlarını ekle (Saatlik: 50 ₺)
INSERT INTO EntryExits (VehicleId, SpotId, EntryTime, ExitTime, HourlyRate, TotalFee, IsCompleted)
SELECT v.Id, p.SpotId, x.EntryTime, x.ExitTime, 50.00, x.TotalFee, 1
FROM (VALUES
    ('01 KLM 44', '06', DATEADD(HOUR, -4, GETDATE()), DATEADD(HOUR, -1, GETDATE()), 150.00), -- 3 saat
    ('34 BJK 19', '14', DATEADD(HOUR, -3, GETDATE()), DATEADD(HOUR, -1, GETDATE()), 100.00), -- 2 saat
    ('06 ANK 06', '24', DATEADD(HOUR, -5, GETDATE()), DATEADD(HOUR, -1, GETDATE()), 200.00), -- 4 saat
    ('35 IZM 35', '07', DATEADD(HOUR, -2, GETDATE()), DATEADD(MINUTE, -10, GETDATE()), 100.00) -- 2 saat
) AS x(Plate, SpotCode, EntryTime, ExitTime, TotalFee)
INNER JOIN Vehicles v ON v.LicensePlate = x.Plate
INNER JOIN ParkingSpots p ON p.SpotCode = x.SpotCode;