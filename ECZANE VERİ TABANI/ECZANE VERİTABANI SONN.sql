USE EczaneDB;
GO

/* ===============================
   STORED PROCEDURE TEMİZLE
================================ */
DROP PROCEDURE IF EXISTS sp_IlacListele;
DROP PROCEDURE IF EXISTS sp_IlacEkle;
DROP PROCEDURE IF EXISTS sp_IlacSil;
DROP PROCEDURE IF EXISTS sp_IlacGuncelle;
GO

/* ===============================
   TRIGGER TEMİZLE
================================ */
DROP TRIGGER IF EXISTS trg_SatisStokDusur;
DROP TRIGGER IF EXISTS trg_StokNegatif;
GO

/* ===============================
   TABLOLARI TEMİZLE (FK SIRASI)
================================ */
DROP TABLE IF EXISTS Satislar;
DROP TABLE IF EXISTS Ilaclar;
DROP TABLE IF EXISTS Musteriler;
DROP TABLE IF EXISTS Tedarikciler;
DROP TABLE IF EXISTS Kategoriler;
GO

/* ===============================
   TABLOLAR
================================ */
CREATE TABLE Kategoriler (
    KategoriID INT IDENTITY PRIMARY KEY,
    KategoriAdi NVARCHAR(50) NOT NULL
);

CREATE TABLE Tedarikciler (
    TedarikciID INT IDENTITY PRIMARY KEY,
    FirmaAdi NVARCHAR(100) NOT NULL,
    Telefon NVARCHAR(20)
);

CREATE TABLE Musteriler (
    MusteriID INT IDENTITY PRIMARY KEY,
    AdSoyad NVARCHAR(100),
    Telefon NVARCHAR(20)
);

CREATE TABLE Ilaclar (
    IlacID INT IDENTITY PRIMARY KEY,
    IlacAdi NVARCHAR(100),
    Fiyat DECIMAL(10,2),
    Stok INT,
    KategoriID INT,
    TedarikciID INT,
    FOREIGN KEY (KategoriID) REFERENCES Kategoriler(KategoriID),
    FOREIGN KEY (TedarikciID) REFERENCES Tedarikciler(TedarikciID)
);

CREATE TABLE Satislar (
    SatisID INT IDENTITY PRIMARY KEY,
    IlacID INT,
    MusteriID INT,
    Adet INT,
    Tarih DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (IlacID) REFERENCES Ilaclar(IlacID),
    FOREIGN KEY (MusteriID) REFERENCES Musteriler(MusteriID)
);
GO

/* ===============================
   VERİLER (20'şer)
================================ */
INSERT INTO Kategoriler VALUES
('Ağrı Kesici'),('Antibiyotik'),('Vitamin'),('Şurup'),('Krem'),
('Sprey'),('Göz Damlası'),('Burun Spreyi'),('Cilt Bakım'),
('Soğuk Algınlığı'),('Alerji'),('Kalp'),('Diyabet'),
('Astım'),('Kas'),('Mide'),('Çocuk'),('Kadın'),('Erkek'),('Yaşlı');

INSERT INTO Tedarikciler VALUES
('Abdi İbrahim','02120000001'),
('Deva','02120000002'),
('Bayer','02120000003'),
('Pfizer','02120000004'),
('Novartis','02120000005'),
('Sanofi','02120000006'),
('GSK','02120000007'),
('Roche','02120000008'),
('Bilim','02120000009'),
('Nobel','02120000010'),
('Zentiva','02120000011'),
('Ali Raif','02120000012'),
('Santa Farma','02120000013'),
('Koçak','02120000014'),
('Recordati','02120000015'),
('World Med','02120000016'),
('Polifarma','02120000017'),
('Nevzat','02120000018'),
('Aris','02120000019'),
('İlko','02120000020');

INSERT INTO Musteriler VALUES
('Ahmet Yılmaz','0501'),
('Mehmet Kaya','0502'),
('Ayşe Demir','0503'),
('Fatma Çelik','0504'),
('Ali Şahin','0505'),
('Zeynep Koç','0506'),
('Emre Aydın','0507'),
('Elif Arslan','0508'),
('Can Öz','0509'),
('Merve Kılıç','0510'),
('Burak Tunç','0511'),
('Seda Ak','0512'),
('Hakan Uslu','0513'),
('Selin Güneş','0514'),
('Okan Yıldız','0515'),
('Ece Karaca','0516'),
('Onur Polat','0517'),
('Deniz Yalçın','0518'),
('Cem Eren','0519'),
('Derya Acar','0520');

INSERT INTO Ilaclar VALUES
('Parol',35,100,1,1),
('Minoset',40,80,1,2),
('Augmentin',120,50,2,3),
('C Vitamini',55,150,3,4),
('Bepanthol',90,60,5,5),
('Nurofen',70,90,1,6),
('Zyrtec',65,40,11,7),
('Ventolin',110,30,14,8),
('Majezik',85,70,1,9),
('Calpol',45,100,17,10),
('Rennie',60,75,16,11),
('Gaviscon',95,45,16,12),
('Otrivine',50,120,8,13),
('Sudocrem',80,65,9,14),
('Dermovate',130,25,5,15),
('Xanax',150,20,12,16),
('Beloc',90,40,12,17),
('Glifor',100,35,13,18),
('Aferin',55,85,10,19),
('Dolven',65,95,1,20);
GO

/* ===============================
   STORED PROCEDURE
================================ */
CREATE PROCEDURE sp_IlacListele
AS
SELECT i.IlacID,i.IlacAdi,i.Fiyat,i.Stok,
       k.KategoriAdi,t.FirmaAdi
FROM Ilaclar i
JOIN Kategoriler k ON i.KategoriID=k.KategoriID
JOIN Tedarikciler t ON i.TedarikciID=t.TedarikciID;
GO

/* ===== İLAÇ EKLE ===== */
CREATE OR ALTER PROCEDURE sp_IlacEkle
    @IlacAdi NVARCHAR(100),
    @Fiyat DECIMAL(10,2),
    @Stok INT,
    @KategoriID INT,
    @TedarikciID INT
AS
INSERT INTO Ilaclar(IlacAdi,Fiyat,Stok,KategoriID,TedarikciID)
VALUES(@IlacAdi,@Fiyat,@Stok,@KategoriID,@TedarikciID);
GO

/* ===== İLAÇ GÜNCELLE ===== */
CREATE OR ALTER PROCEDURE sp_IlacGuncelle
    @IlacID INT,
    @Fiyat DECIMAL(10,2),
    @Stok INT
AS
UPDATE Ilaclar
SET Fiyat=@Fiyat, Stok=@Stok
WHERE IlacID=@IlacID;
GO

/* ===== İLAÇ SİL ===== */
CREATE OR ALTER PROCEDURE sp_IlacSil
    @IlacID INT
AS
DELETE FROM Ilaclar WHERE IlacID=@IlacID;
GO
CREATE OR ALTER PROCEDURE sp_KategoriListele
AS
SELECT * FROM Kategoriler;
GO

CREATE OR ALTER PROCEDURE sp_KategoriEkle
    @KategoriAdi NVARCHAR(50)
AS
INSERT INTO Kategoriler(KategoriAdi)
VALUES(@KategoriAdi);
GO

CREATE OR ALTER PROCEDURE sp_KategoriGuncelle
    @ID INT,
    @Ad NVARCHAR(50)
AS
UPDATE Kategoriler
SET KategoriAdi=@Ad
WHERE KategoriID=@ID;
GO

CREATE OR ALTER PROCEDURE sp_KategoriSil
    @ID INT
AS
DELETE FROM Kategoriler WHERE KategoriID=@ID;
GO
CREATE OR ALTER PROCEDURE sp_TedarikciListele
AS
SELECT * FROM Tedarikciler;
GO

CREATE OR ALTER PROCEDURE sp_TedarikciEkle
    @FirmaAdi NVARCHAR(100),
    @Telefon NVARCHAR(20)
AS
INSERT INTO Tedarikciler(FirmaAdi,Telefon)
VALUES(@FirmaAdi,@Telefon);
GO

CREATE OR ALTER PROCEDURE sp_TedarikciGuncelle
    @TedarikciID INT,
    @FirmaAdi NVARCHAR(100),
    @Telefon NVARCHAR(20)
AS
UPDATE Tedarikciler
SET FirmaAdi=@FirmaAdi, Telefon=@Telefon
WHERE TedarikciID=@TedarikciID;
GO

CREATE OR ALTER PROCEDURE sp_TedarikciSil
    @TedarikciID INT
AS
DELETE FROM Tedarikciler WHERE TedarikciID=@TedarikciID;
GO
CREATE OR ALTER PROCEDURE sp_MusteriListele
AS
SELECT * FROM Musteriler;
GO

CREATE OR ALTER PROCEDURE sp_MusteriEkle
    @AdSoyad NVARCHAR(100),
    @Telefon NVARCHAR(20)
AS
INSERT INTO Musteriler(AdSoyad,Telefon)
VALUES(@AdSoyad,@Telefon);
GO

CREATE OR ALTER PROCEDURE sp_MusteriGuncelle
    @MusteriID INT,
    @AdSoyad NVARCHAR(100),
    @Telefon NVARCHAR(20)
AS
UPDATE Musteriler
SET AdSoyad=@AdSoyad, Telefon=@Telefon
WHERE MusteriID=@MusteriID;
GO

CREATE OR ALTER PROCEDURE sp_MusteriSil
    @MusteriID INT
AS
DELETE FROM Musteriler WHERE MusteriID=@MusteriID;
GO
USE EczaneDB;
GO
CREATE OR ALTER TRIGGER trg_SatisStokDusur
ON Satislar
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Ilaclar
    SET Stok = Stok - i.Adet
    FROM Ilaclar il
    INNER JOIN inserted i ON il.IlacID = i.IlacID;
END;
GO

CREATE OR ALTER TRIGGER trg_StokNegatif
ON Ilaclar
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM Ilaclar WHERE Stok < 0)
    BEGIN
        RAISERROR('Stok 0 dan küçük olamaz!',16,1);
        ROLLBACK TRANSACTION;
    END
END;
GO


SELECT * FROM Kategoriler;
SELECT * FROM Tedarikciler;
SELECT * FROM Musteriler;
SELECT * FROM Ilaclar;

EXEC sp_IlacListele;
