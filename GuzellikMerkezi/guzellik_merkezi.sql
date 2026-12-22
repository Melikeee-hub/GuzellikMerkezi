-- GÜZELLİK MERKEZİ OTOMASYONU - SQLite veritabanı
-- Bu dosya BOŞ bir veritabanında bir kez çalıştırılır.
-- Tarihler yyyy-MM-dd biçiminde tutulur.

PRAGMA foreign_keys = ON;  -- Not: C# tarafında her bağlantıda da açılmalı

-- 1) Müşteriler
CREATE TABLE Musteriler (
    MusteriId   INTEGER PRIMARY KEY AUTOINCREMENT,
    Ad          TEXT NOT NULL,
    Soyad       TEXT NOT NULL,
    Telefon     TEXT NOT NULL UNIQUE,
    KayitTarihi TEXT NOT NULL DEFAULT (date('now','localtime')),
    Notlar      TEXT
);

-- 2) Hizmetler (lazer, cilt bakımı...)
CREATE TABLE Hizmetler (
    HizmetId    INTEGER PRIMARY KEY AUTOINCREMENT,
    HizmetAdi   TEXT NOT NULL UNIQUE,
    SeansSayisi INTEGER NOT NULL CHECK (SeansSayisi > 0),
    Fiyat       NUMERIC NOT NULL CHECK (Fiyat >= 0)
);

-- 3) Paketler: bir müşteriye satılan hizmet
-- Ücret ve seans burada da tutulur; hizmetin fiyatı sonradan değişirse eski satış bozulmaz.
CREATE TABLE Paketler (
    PaketId      INTEGER PRIMARY KEY AUTOINCREMENT,
    MusteriId    INTEGER NOT NULL REFERENCES Musteriler(MusteriId),
    HizmetId     INTEGER NOT NULL REFERENCES Hizmetler(HizmetId),
    SatisTarihi  TEXT NOT NULL DEFAULT (date('now','localtime')),
    ToplamSeans  INTEGER NOT NULL CHECK (ToplamSeans > 0),
    ToplamUcret  NUMERIC NOT NULL CHECK (ToplamUcret >= 0),
    TaksitSayisi INTEGER NOT NULL DEFAULT 1 CHECK (TaksitSayisi >= 1)  -- 1 = peşin
);

-- 4) Seanslar: müşterinin geldiği / geleceği günler
CREATE TABLE Seanslar (
    SeansId INTEGER PRIMARY KEY AUTOINCREMENT,
    PaketId INTEGER NOT NULL REFERENCES Paketler(PaketId),
    Tarih   TEXT NOT NULL,
    Saat    TEXT NOT NULL,
    Durum   TEXT NOT NULL DEFAULT 'Bekliyor'
            CHECK (Durum IN ('Bekliyor','Geldi','Gelmedi'))
);

-- 5) Ödemeler
CREATE TABLE Odemeler (
    OdemeId INTEGER PRIMARY KEY AUTOINCREMENT,
    PaketId INTEGER NOT NULL REFERENCES Paketler(PaketId),
    Tarih   TEXT NOT NULL DEFAULT (date('now','localtime')),
    Tutar   NUMERIC NOT NULL CHECK (Tutar > 0)
);

-- Kalan seans, kalan borç ve ödeme durumunu otomatik hesaplayan görünüm
CREATE VIEW PaketOzeti AS
SELECT t.*,
       t.ToplamSeans - t.GelinenSeans AS KalanSeans,
       t.ToplamUcret - t.Odenen       AS KalanBorc,
       CASE WHEN t.Odenen >= t.ToplamUcret THEN 'Ödendi'
            WHEN t.Odenen > 0              THEN 'Kısmen ödendi'
            ELSE 'Ödenmedi' END       AS OdemeDurumu
FROM (
    SELECT p.PaketId, p.MusteriId,
           m.Ad || ' ' || m.Soyad AS Musteri,
           m.Telefon, h.HizmetAdi, p.SatisTarihi,
           p.ToplamSeans, p.ToplamUcret, p.TaksitSayisi,
           (SELECT COUNT(*) FROM Seanslar s
             WHERE s.PaketId = p.PaketId AND s.Durum = 'Geldi') AS GelinenSeans,
           (SELECT COALESCE(SUM(o.Tutar), 0) FROM Odemeler o
             WHERE o.PaketId = p.PaketId) AS Odenen
    FROM Paketler p
    JOIN Musteriler m ON m.MusteriId = p.MusteriId
    JOIN Hizmetler  h ON h.HizmetId  = p.HizmetId
) t;

-- Ana ekrandaki üç kutu
CREATE VIEW AnaEkran AS
SELECT (SELECT COUNT(*) FROM Seanslar
         WHERE Tarih = date('now','localtime')) AS BugunkuSeans,
       (SELECT COALESCE(SUM(Tutar), 0) FROM Odemeler
         WHERE strftime('%Y-%m', Tarih) = strftime('%Y-%m','now','localtime')) AS BuAykiGelir,
       (SELECT COALESCE(SUM(KalanBorc), 0) FROM PaketOzeti) AS ToplamAlacak;

-- DENEME VERİLERİ (tamamı uydurma)
INSERT INTO Musteriler (Ad, Soyad, Telefon, Notlar) VALUES
 ('Ayşe',  'Örnek',  '0500 000 00 01', NULL),
 ('Zeynep','Deneme', '0500 000 00 02', 'Öğleden sonra gelmek istiyor'),
 ('Elif',  'Test',   '0500 000 00 03', NULL);

INSERT INTO Hizmetler (HizmetAdi, SeansSayisi, Fiyat) VALUES
 ('Lazer Epilasyon', 8, 6000),
 ('Cilt Bakımı',     4, 3000),
 ('Kaş Tasarımı',    1,  500);

INSERT INTO Paketler (MusteriId, HizmetId, ToplamSeans, ToplamUcret, TaksitSayisi) VALUES
 (1, 1, 8, 6000, 3),
 (2, 2, 4, 3000, 1),
 (3, 3, 1,  500, 1);

INSERT INTO Seanslar (PaketId, Tarih, Saat, Durum) VALUES
 (1, date('now','localtime','-30 day'), '14:00', 'Geldi'),
 (1, date('now','localtime'),           '14:00', 'Bekliyor'),
 (2, date('now','localtime','-7 day'),  '11:00', 'Gelmedi'),
 (2, date('now','localtime'),           '16:30', 'Bekliyor');

INSERT INTO Odemeler (PaketId, Tutar) VALUES
 (1, 2000),
 (2, 3000);
