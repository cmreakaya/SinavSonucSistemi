-- ============================================================
-- SINAV SONUÇ SİSTEMİ - VERİTABANI KURULUM SCRIPTI
-- Doğuş Üniversitesi - Cemre Akkaya - 202507125009
-- ============================================================

CREATE DATABASE IF NOT EXISTS sinav_sonuc_db CHARACTER SET utf8 COLLATE utf8_turkish_ci;
USE sinav_sonuc_db;

-- --------------------------------------------------------
-- KULLANICILAR TABLOSU (Öğretmen ve Öğrenci girişi)
-- --------------------------------------------------------
CREATE TABLE IF NOT EXISTS Kullanicilar (
    KullaniciID INT AUTO_INCREMENT PRIMARY KEY,
    KullaniciAdi VARCHAR(50) NOT NULL UNIQUE,
    Sifre VARCHAR(255) NOT NULL,
    Rol ENUM('Ogretmen', 'Ogrenci') NOT NULL,
    OgrenciID INT NULL,  -- Öğrenci rolü için bağlantı
    AdSoyad VARCHAR(100) NOT NULL
);

-- --------------------------------------------------------
-- ÖĞRENCİLER TABLOSU
-- --------------------------------------------------------
CREATE TABLE IF NOT EXISTS Ogrenciler (
    OgrenciID INT AUTO_INCREMENT PRIMARY KEY,
    Ad VARCHAR(50) NOT NULL,
    Soyad VARCHAR(50) NOT NULL,
    Numara VARCHAR(20) NOT NULL UNIQUE,
    Sinif VARCHAR(20),
    Email VARCHAR(100)
);

-- --------------------------------------------------------
-- DERSLER TABLOSU
-- --------------------------------------------------------
CREATE TABLE IF NOT EXISTS Dersler (
    DersID INT AUTO_INCREMENT PRIMARY KEY,
    DersAdi VARCHAR(100) NOT NULL,
    DersKodu VARCHAR(20) NOT NULL UNIQUE,
    Ogretmen VARCHAR(100)
);

-- --------------------------------------------------------
-- NOTLAR TABLOSU
-- --------------------------------------------------------
CREATE TABLE IF NOT EXISTS Notlar (
    NotID INT AUTO_INCREMENT PRIMARY KEY,
    OgrenciID INT NOT NULL,
    DersID INT NOT NULL,
    Vize DECIMAL(5,2) DEFAULT 0,
    Final DECIMAL(5,2) DEFAULT 0,
    Ortalama DECIMAL(5,2) GENERATED ALWAYS AS (ROUND((Vize * 0.40) + (Final * 0.60), 2)) STORED,
    HarfNotu VARCHAR(3) DEFAULT NULL,
    Durum VARCHAR(10) DEFAULT NULL,
    FOREIGN KEY (OgrenciID) REFERENCES Ogrenciler(OgrenciID) ON DELETE CASCADE,
    FOREIGN KEY (DersID) REFERENCES Dersler(DersID) ON DELETE CASCADE,
    UNIQUE KEY (OgrenciID, DersID)
);

-- --------------------------------------------------------
-- ÖRNEK VERİLER
-- --------------------------------------------------------

-- Öğretmen kullanıcısı (şifre: ogretmen123)
INSERT INTO Kullanicilar (KullaniciAdi, Sifre, Rol, AdSoyad)
VALUES ('ogretmen', 'ogretmen123', 'Ogretmen', 'Prof. Dr. Ahmet Yılmaz');

-- Dersler
INSERT INTO Dersler (DersAdi, DersKodu, Ogretmen) VALUES
('Görsel Programlama', 'BLM201', 'Prof. Dr. Ahmet Yılmaz'),
('Veri Tabanı Yönetimi', 'BLM202', 'Prof. Dr. Ahmet Yılmaz'),
('Web Tasarımı', 'BLM203', 'Prof. Dr. Ahmet Yılmaz');

-- Örnek öğrenciler
INSERT INTO Ogrenciler (Ad, Soyad, Numara, Sinif, Email) VALUES
('Cemre', 'Akkaya', '202507125009', '1-A', 'cemre@dogus.edu.tr'),
('Ali', 'Demir', '202507125010', '1-A', 'ali@dogus.edu.tr'),
('Ayşe', 'Kaya', '202507125011', '1-A', 'ayse@dogus.edu.tr'),
('Mehmet', 'Çelik', '202507125012', '1-B', 'mehmet@dogus.edu.tr'),
('Zeynep', 'Yıldız', '202507125013', '1-B', 'zeynep@dogus.edu.tr');

-- Öğrenci kullanıcıları
INSERT INTO Kullanicilar (KullaniciAdi, Sifre, Rol, OgrenciID, AdSoyad) VALUES
('202507125009', '202507125009', 'Ogrenci', 1, 'Cemre Akkaya'),
('202507125010', '202507125010', 'Ogrenci', 2, 'Ali Demir'),
('202507125011', '202507125011', 'Ogrenci', 3, 'Ayşe Kaya'),
('202507125012', '202507125012', 'Ogrenci', 4, 'Mehmet Çelik'),
('202507125013', '202507125013', 'Ogrenci', 5, 'Zeynep Yıldız');

-- Örnek notlar
INSERT INTO Notlar (OgrenciID, DersID, Vize, Final) VALUES
(1, 1, 75, 85),
(1, 2, 80, 90),
(2, 1, 60, 55),
(2, 2, 70, 65),
(3, 1, 90, 95),
(4, 1, 45, 40),
(5, 1, 88, 92);

-- Harf notlarını güncelle
UPDATE Notlar SET
    HarfNotu = CASE
        WHEN Ortalama >= 90 THEN 'AA'
        WHEN Ortalama >= 85 THEN 'BA'
        WHEN Ortalama >= 80 THEN 'BB'
        WHEN Ortalama >= 75 THEN 'CB'
        WHEN Ortalama >= 70 THEN 'CC'
        WHEN Ortalama >= 65 THEN 'DC'
        WHEN Ortalama >= 60 THEN 'DD'
        WHEN Ortalama >= 50 THEN 'FD'
        ELSE 'FF'
    END,
    Durum = CASE
        WHEN Ortalama >= 60 THEN 'GEÇTİ'
        ELSE 'KALDI'
    END;
