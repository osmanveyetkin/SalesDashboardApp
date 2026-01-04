-- =====================================================
-- APPLE SATIŞ ANALİZ DASHBOARD - VERİTABANI KURULUM SCRİPTİ
-- =====================================================
-- Bu script Microsoft SQL Server için hazırlanmıştır.
-- Tek seferde çalıştırılabilir.
-- =====================================================

-- Veritabanı varsa sil ve yeniden oluştur
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'AppleSalesDB')
BEGIN
    ALTER DATABASE AppleSalesDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE AppleSalesDB;
END
GO

CREATE DATABASE AppleSalesDB;
GO

USE AppleSalesDB;
GO

-- =====================================================
-- TABLO YAPILARI
-- =====================================================

-- 1. KATEGORİLER TABLOSU
CREATE TABLE Kategoriler (
    KategoriID INT PRIMARY KEY IDENTITY(1,1),
    KategoriAd NVARCHAR(50) NOT NULL,
    Aciklama NVARCHAR(200)
);
GO

-- 2. ÜRÜNLER TABLOSU
CREATE TABLE Urunler (
    UrunID INT PRIMARY KEY IDENTITY(1,1),
    KategoriID INT NOT NULL FOREIGN KEY REFERENCES Kategoriler(KategoriID),
    UrunAd NVARCHAR(100) NOT NULL,
    BirimMaliyet DECIMAL(18,2) NOT NULL,  -- Ürünün maliyeti (kar hesabı için)
    BirimFiyat DECIMAL(18,2) NOT NULL,     -- Satış fiyatı
    StokDurumu BIT DEFAULT 1              -- 1: Aktif, 0: Pasif
);
GO

-- 3. SATIŞLAR TABLOSU
CREATE TABLE Satislar (
    SatisID INT PRIMARY KEY IDENTITY(1,1),
    UrunID INT NOT NULL FOREIGN KEY REFERENCES Urunler(UrunID),
    Adet INT NOT NULL,
    BirimFiyat DECIMAL(18,2) NOT NULL,     -- Satış anındaki birim fiyat
    Maliyet DECIMAL(18,2) NOT NULL,        -- Satış anındaki maliyet
    ToplamTutar AS (Adet * BirimFiyat),    -- Hesaplanan alan
    ToplamKar AS (Adet * (BirimFiyat - Maliyet)), -- Hesaplanan kar
    SatisTarihi DATETIME NOT NULL
);
GO

-- =====================================================
-- KATEGORİLERİ EKLE
-- =====================================================
INSERT INTO Kategoriler (KategoriAd, Aciklama) VALUES 
    ('iPhone', 'Apple akıllı telefonlar'),
    ('MacBook', 'Apple dizüstü bilgisayarlar'),
    ('iPad', 'Apple tabletler'),
    ('iMac', 'Apple masaüstü bilgisayarlar'),
    ('Apple Watch', 'Apple akıllı saatler'),
    ('AirPods', 'Apple kablosuz kulaklıklar'),
    ('Aksesuar', 'Apple aksesuarları');
GO

-- =====================================================
-- ÜRÜNLERİ EKLE (Güncel Apple Ürün Gamı)
-- =====================================================
-- iPhone Serisi (KategoriID = 1)
INSERT INTO Urunler (KategoriID, UrunAd, BirimMaliyet, BirimFiyat) VALUES
    (1, 'iPhone 15', 650, 799),
    (1, 'iPhone 15 Plus', 700, 899),
    (1, 'iPhone 15 Pro', 850, 999),
    (1, 'iPhone 15 Pro Max', 950, 1199),
    (1, 'iPhone 16', 700, 849),
    (1, 'iPhone 16 Plus', 750, 949),
    (1, 'iPhone 16 Pro', 900, 1099),
    (1, 'iPhone 16 Pro Max', 1000, 1299),
    (1, 'iPhone 17', 750, 899),
    (1, 'iPhone 17 Pro', 950, 1149),
    (1, 'iPhone 17 Pro Max', 1050, 1349);

-- MacBook Serisi (KategoriID = 2)
INSERT INTO Urunler (KategoriID, UrunAd, BirimMaliyet, BirimFiyat) VALUES
    (2, 'MacBook Air 13" M3', 850, 1099),
    (2, 'MacBook Air 15" M3', 950, 1299),
    (2, 'MacBook Pro 14" M3', 1200, 1599),
    (2, 'MacBook Pro 14" M3 Pro', 1500, 1999),
    (2, 'MacBook Pro 16" M3 Pro', 1800, 2499),
    (2, 'MacBook Pro 16" M3 Max', 2200, 3499);

-- iPad Serisi (KategoriID = 3)
INSERT INTO Urunler (KategoriID, UrunAd, BirimMaliyet, BirimFiyat) VALUES
    (3, 'iPad 10. Nesil', 300, 449),
    (3, 'iPad Air 11" M2', 450, 599),
    (3, 'iPad Air 13" M2', 550, 799),
    (3, 'iPad Pro 11" M4', 700, 999),
    (3, 'iPad Pro 13" M4', 900, 1299),
    (3, 'iPad mini 7', 350, 499);

-- iMac Serisi (KategoriID = 4)
INSERT INTO Urunler (KategoriID, UrunAd, BirimMaliyet, BirimFiyat) VALUES
    (4, 'iMac 24" M3', 1000, 1299),
    (4, 'iMac 24" M3 (10-Core)', 1200, 1499),
    (4, 'Mac mini M2', 450, 599),
    (4, 'Mac mini M2 Pro', 900, 1299),
    (4, 'Mac Studio M2 Max', 1500, 1999),
    (4, 'Mac Studio M2 Ultra', 2800, 3999),
    (4, 'Mac Pro M2 Ultra', 5000, 6999);

-- Apple Watch Serisi (KategoriID = 5)
INSERT INTO Urunler (KategoriID, UrunAd, BirimMaliyet, BirimFiyat) VALUES
    (5, 'Apple Watch Series 9 41mm', 280, 399),
    (5, 'Apple Watch Series 9 45mm', 310, 429),
    (5, 'Apple Watch Series 10 42mm', 290, 399),
    (5, 'Apple Watch Series 10 46mm', 320, 429),
    (5, 'Apple Watch Ultra 2', 550, 799),
    (5, 'Apple Watch SE 2. Nesil', 180, 249);

-- AirPods Serisi (KategoriID = 6)
INSERT INTO Urunler (KategoriID, UrunAd, BirimMaliyet, BirimFiyat) VALUES
    (6, 'AirPods 4', 90, 129),
    (6, 'AirPods 4 ANC', 120, 179),
    (6, 'AirPods Pro 2', 150, 249),
    (6, 'AirPods Max', 380, 549);

-- Aksesuar Serisi (KategoriID = 7)
INSERT INTO Urunler (KategoriID, UrunAd, BirimMaliyet, BirimFiyat) VALUES
    (7, 'Apple Pencil Pro', 80, 129),
    (7, 'Apple Pencil USB-C', 50, 79),
    (7, 'Magic Keyboard', 200, 299),
    (7, 'Magic Mouse', 60, 99),
    (7, 'Magic Trackpad', 90, 149),
    (7, 'AirTag 4lü Paket', 70, 99);
GO

-- =====================================================
-- RASTGELE 1000 SATIŞ VERİSİ ÜRET
-- 2024-2025 yıllarına yayılmış (Q1-Q4 analizi için)
-- =====================================================
DECLARE @i INT = 0;
DECLARE @UrunID INT;
DECLARE @Adet INT;
DECLARE @BirimFiyat DECIMAL(18,2);
DECLARE @Maliyet DECIMAL(18,2);
DECLARE @SatisTarihi DATETIME;
DECLARE @TarihOffset INT;

-- Rastgele sayı üretimi için seed
SET NOCOUNT ON;

WHILE @i < 1000
BEGIN
    -- Rastgele ürün seç
    SELECT TOP 1 
        @UrunID = UrunID,
        @BirimFiyat = BirimFiyat,
        @Maliyet = BirimMaliyet
    FROM Urunler 
    ORDER BY NEWID();
    
    -- Rastgele adet (1-8 arası, iPhone ve MacBook için daha düşük, aksesuar için daha yüksek)
    SET @Adet = CASE 
        WHEN @UrunID <= 11 THEN (ABS(CHECKSUM(NEWID())) % 3) + 1  -- iPhone: 1-3
        WHEN @UrunID <= 17 THEN (ABS(CHECKSUM(NEWID())) % 2) + 1  -- MacBook: 1-2
        WHEN @UrunID <= 23 THEN (ABS(CHECKSUM(NEWID())) % 3) + 1  -- iPad: 1-3
        WHEN @UrunID <= 30 THEN (ABS(CHECKSUM(NEWID())) % 2) + 1  -- iMac: 1-2
        WHEN @UrunID <= 36 THEN (ABS(CHECKSUM(NEWID())) % 4) + 1  -- Watch: 1-4
        WHEN @UrunID <= 40 THEN (ABS(CHECKSUM(NEWID())) % 5) + 1  -- AirPods: 1-5
        ELSE (ABS(CHECKSUM(NEWID())) % 8) + 1                      -- Aksesuar: 1-8
    END;
    
    -- Tarih: 2024-01-01 ile 2025-12-31 arası (730 gün)
    SET @TarihOffset = ABS(CHECKSUM(NEWID())) % 730;
    SET @SatisTarihi = DATEADD(DAY, @TarihOffset, '2024-01-01');
    
    -- Saat ekle (09:00 - 21:00 arası)
    SET @SatisTarihi = DATEADD(HOUR, 9 + (ABS(CHECKSUM(NEWID())) % 12), @SatisTarihi);
    SET @SatisTarihi = DATEADD(MINUTE, ABS(CHECKSUM(NEWID())) % 60, @SatisTarihi);
    
    -- Satış kaydını ekle
    INSERT INTO Satislar (UrunID, Adet, BirimFiyat, Maliyet, SatisTarihi)
    VALUES (@UrunID, @Adet, @BirimFiyat, @Maliyet, @SatisTarihi);
    
    SET @i = @i + 1;
END

SET NOCOUNT OFF;
GO

-- =====================================================
-- DOĞRULAMA SORGULARI (Veri kontrolü için)
-- =====================================================

-- Toplam satış sayısı
SELECT 'Toplam Satış Sayısı' AS Bilgi, COUNT(*) AS Deger FROM Satislar;

-- Yıla göre dağılım
SELECT 
    YEAR(SatisTarihi) AS Yil,
    COUNT(*) AS SatisSayisi,
    SUM(ToplamTutar) AS ToplamCiro,
    SUM(ToplamKar) AS ToplamKar
FROM Satislar
GROUP BY YEAR(SatisTarihi)
ORDER BY Yil;

-- Çeyreğe göre dağılım
SELECT 
    YEAR(SatisTarihi) AS Yil,
    DATEPART(QUARTER, SatisTarihi) AS Ceyrek,
    COUNT(*) AS SatisSayisi,
    SUM(ToplamTutar) AS ToplamCiro,
    SUM(ToplamKar) AS ToplamKar
FROM Satislar
GROUP BY YEAR(SatisTarihi), DATEPART(QUARTER, SatisTarihi)
ORDER BY Yil, Ceyrek;

-- Kategori bazlı satış
SELECT 
    K.KategoriAd,
    COUNT(*) AS SatisSayisi,
    SUM(S.ToplamTutar) AS ToplamCiro,
    SUM(S.ToplamKar) AS ToplamKar
FROM Satislar S
JOIN Urunler U ON S.UrunID = U.UrunID
JOIN Kategoriler K ON U.KategoriID = K.KategoriID
GROUP BY K.KategoriAd
ORDER BY ToplamCiro DESC;

-- Top 5 ürün
SELECT TOP 5
    U.UrunAd,
    COUNT(*) AS SatisSayisi,
    SUM(S.Adet) AS ToplamAdet,
    SUM(S.ToplamTutar) AS ToplamCiro
FROM Satislar S
JOIN Urunler U ON S.UrunID = U.UrunID
GROUP BY U.UrunAd
ORDER BY ToplamCiro DESC;

PRINT 'AppleSalesDB veritabanı başarıyla oluşturuldu ve 1000 satış verisi eklendi!';
GO
