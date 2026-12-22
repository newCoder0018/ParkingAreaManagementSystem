-- 1. Mevcut park yerlerinin kodlarını bozmadan güncelle (EntryExits kayıtları silinmesin diye)
UPDATE ParkingSpots SET SpotCode = '00' WHERE SpotCode = 'G-01';
UPDATE ParkingSpots SET SpotCode = '01' WHERE SpotCode = 'G-02';
UPDATE ParkingSpots SET SpotCode = '10' WHERE SpotCode = 'F-01';
UPDATE ParkingSpots SET SpotCode = '20' WHERE SpotCode = 'S-09';
UPDATE ParkingSpots SET SpotCode = '30' WHERE SpotCode = 'V-01';

-- 2. Ground Floor (02 - 09 arasını ekle)
INSERT INTO ParkingSpots (SpotCode, SpotType, IsOccupied, FloorId)
SELECT v.Code, 'Standart', 0, f.FloorId
FROM Floors f
CROSS JOIN (VALUES ('02'),('03'),('04'),('05'),('06'),('07'),('08'),('09')) AS v(Code)
WHERE f.FloorName = 'Ground Floor'
  AND NOT EXISTS (SELECT 1 FROM ParkingSpots p WHERE p.SpotCode = v.Code);

-- 3. 1st Floor (11 - 19 arasını ekle)
INSERT INTO ParkingSpots (SpotCode, SpotType, IsOccupied, FloorId)
SELECT v.Code, 'Standart', 0, f.FloorId
FROM Floors f
CROSS JOIN (VALUES ('11'),('12'),('13'),('14'),('15'),('16'),('17'),('18'),('19')) AS v(Code)
WHERE f.FloorName = '1st Floor'
  AND NOT EXISTS (SELECT 1 FROM ParkingSpots p WHERE p.SpotCode = v.Code);

-- 4. 2nd Floor (21 - 29 arasını ekle)
INSERT INTO ParkingSpots (SpotCode, SpotType, IsOccupied, FloorId)
SELECT v.Code, 'Standart', 0, f.FloorId
FROM Floors f
CROSS JOIN (VALUES ('21'),('22'),('23'),('24'),('25'),('26'),('27'),('28'),('29')) AS v(Code)
WHERE f.FloorName = '2nd Floor'
  AND NOT EXISTS (SELECT 1 FROM ParkingSpots p WHERE p.SpotCode = v.Code);

-- 5. VIP Floor (31 - 39 arasını ekle)
INSERT INTO ParkingSpots (SpotCode, SpotType, IsOccupied, FloorId)
SELECT v.Code, 'Abonelik Özel', 0, f.FloorId
FROM Floors f
CROSS JOIN (VALUES ('31'),('32'),('33'),('34'),('35'),('36'),('37'),('38'),('39')) AS v(Code)
WHERE f.FloorName = 'VIP Floor'
  AND NOT EXISTS (SELECT 1 FROM ParkingSpots p WHERE p.SpotCode = v.Code);
  UPDATE Floors SET Capacity = 10;