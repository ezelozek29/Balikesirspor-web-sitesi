/* =========================================================
   BALIKESIRSPOR WEB SITESI - VERITABANI SEMASI
   MSSQL / Database First
   Calistirma sirasi: 01_Schema.sql  ->  02_SeedData.sql
   ========================================================= */

IF DB_ID('BalikesirsporDb') IS NULL
    CREATE DATABASE BalikesirsporDb;
GO

USE BalikesirsporDb;
GO

/* ---------------------------------------------------------
   1) SAYFALAR
   Admin panelinden guncellenen serbest metin sayfalari.
   Slug = URL/anahtar ("hakkimizda", "tarihce", "iletisim-bilgi")
   Kod tarafinda ID yerine Slug ile cagrilir -> ID degisse bile kod bozulmaz.
   --------------------------------------------------------- */
IF OBJECT_ID('dbo.Sayfalar') IS NULL
CREATE TABLE dbo.Sayfalar
(
    Id               INT IDENTITY(1,1) NOT NULL,
    Slug             NVARCHAR(50)      NOT NULL,
    Baslik           NVARCHAR(150)     NOT NULL,
    Icerik           NVARCHAR(MAX)     NOT NULL,
    GuncellemeTarihi DATETIME2(0)      NOT NULL CONSTRAINT DF_Sayfalar_Guncelleme DEFAULT (SYSDATETIME()),
    CONSTRAINT PK_Sayfalar   PRIMARY KEY (Id),
    CONSTRAINT UQ_Sayfalar_Slug UNIQUE (Slug)   -- ayni slug iki kez olamaz
);
GO

/* ---------------------------------------------------------
   2) HABER KATEGORILERI  --(1..N)-->  HABERLER
   --------------------------------------------------------- */
IF OBJECT_ID('dbo.HaberKategorileri') IS NULL
CREATE TABLE dbo.HaberKategorileri
(
    Id INT IDENTITY(1,1) NOT NULL,
    Ad NVARCHAR(50)      NOT NULL,
    CONSTRAINT PK_HaberKategorileri PRIMARY KEY (Id),
    CONSTRAINT UQ_HaberKategorileri_Ad UNIQUE (Ad)
);
GO

IF OBJECT_ID('dbo.Haberler') IS NULL
CREATE TABLE dbo.Haberler
(
    Id           INT IDENTITY(1,1) NOT NULL,
    Baslik       NVARCHAR(200)     NOT NULL,
    Ozet         NVARCHAR(500)     NULL,
    Icerik       NVARCHAR(MAX)     NOT NULL,
    ResimUrl     NVARCHAR(300)     NULL,
    YayinTarihi  DATETIME2(0)      NOT NULL CONSTRAINT DF_Haberler_Yayin DEFAULT (SYSDATETIME()),
    KategoriId   INT               NOT NULL,          -- FK
    Aktif        BIT               NOT NULL CONSTRAINT DF_Haberler_Aktif DEFAULT (1),
    CONSTRAINT PK_Haberler PRIMARY KEY (Id),
    CONSTRAINT FK_Haberler_HaberKategorileri
        FOREIGN KEY (KategoriId) REFERENCES dbo.HaberKategorileri(Id)
        ON DELETE NO ACTION      -- kategoriyi silmek haberleri silmesin
);
GO
CREATE INDEX IX_Haberler_KategoriId  ON dbo.Haberler(KategoriId);
CREATE INDEX IX_Haberler_YayinTarihi ON dbo.Haberler(YayinTarihi DESC);
GO

/* ---------------------------------------------------------
   3) POZISYONLAR  --(1..N)-->  OYUNCULAR
   --------------------------------------------------------- */
IF OBJECT_ID('dbo.Pozisyonlar') IS NULL
CREATE TABLE dbo.Pozisyonlar
(
    Id     INT IDENTITY(1,1) NOT NULL,
    Ad     NVARCHAR(50)      NOT NULL,
    SiraNo INT               NOT NULL CONSTRAINT DF_Pozisyonlar_Sira DEFAULT (0),
    CONSTRAINT PK_Pozisyonlar PRIMARY KEY (Id),
    CONSTRAINT UQ_Pozisyonlar_Ad UNIQUE (Ad)
);
GO

IF OBJECT_ID('dbo.Oyuncular') IS NULL
CREATE TABLE dbo.Oyuncular
(
    Id          INT IDENTITY(1,1) NOT NULL,
    Ad          NVARCHAR(60)      NOT NULL,
    Soyad       NVARCHAR(60)      NOT NULL,
    FormaNo     INT               NULL,
    DogumTarihi DATE              NULL,
    Uyruk       NVARCHAR(50)      NULL,
    FotoUrl     NVARCHAR(300)     NULL,
    PozisyonId  INT               NOT NULL,           -- FK
    Aktif       BIT               NOT NULL CONSTRAINT DF_Oyuncular_Aktif DEFAULT (1),
    CONSTRAINT PK_Oyuncular PRIMARY KEY (Id),
    CONSTRAINT FK_Oyuncular_Pozisyonlar
        FOREIGN KEY (PozisyonId) REFERENCES dbo.Pozisyonlar(Id)
        ON DELETE NO ACTION
);
GO
CREATE INDEX IX_Oyuncular_PozisyonId ON dbo.Oyuncular(PozisyonId);
GO

/* ---------------------------------------------------------
   4) TAKIMLAR  --(1..N)-->  MACLAR   (AYNI TABLOYA IKI FK!)
   Bir mac kaydinin hem ev sahibi hem deplasman takimi vardir.
   Ikisi de Takimlar tablosunu isaret eder.
   Bu yuzden ON DELETE CASCADE KULLANILAMAZ -> "cycles or multiple
   cascade paths" hatasi alinir. Ikisinde de NO ACTION zorunlu.
   --------------------------------------------------------- */
IF OBJECT_ID('dbo.Takimlar') IS NULL
CREATE TABLE dbo.Takimlar
(
    Id      INT IDENTITY(1,1) NOT NULL,
    Ad      NVARCHAR(100)     NOT NULL,
    LogoUrl NVARCHAR(300)     NULL,
    CONSTRAINT PK_Takimlar PRIMARY KEY (Id),
    CONSTRAINT UQ_Takimlar_Ad UNIQUE (Ad)
);
GO

IF OBJECT_ID('dbo.Maclar') IS NULL
CREATE TABLE dbo.Maclar
(
    Id           INT IDENTITY(1,1) NOT NULL,
    EvSahibiId   INT               NOT NULL,          -- FK -> Takimlar
    DeplasmanId  INT               NOT NULL,          -- FK -> Takimlar
    Tarih        DATETIME2(0)      NOT NULL,
    Stadyum      NVARCHAR(150)     NULL,
    Hafta        INT               NULL,
    EvSkor       INT               NULL,              -- oynanmadiysa NULL
    DeplasmanSkor INT              NULL,
    Oynandi      BIT               NOT NULL CONSTRAINT DF_Maclar_Oynandi DEFAULT (0),
    CONSTRAINT PK_Maclar PRIMARY KEY (Id),
    CONSTRAINT FK_Maclar_EvSahibi
        FOREIGN KEY (EvSahibiId)  REFERENCES dbo.Takimlar(Id) ON DELETE NO ACTION,
    CONSTRAINT FK_Maclar_Deplasman
        FOREIGN KEY (DeplasmanId) REFERENCES dbo.Takimlar(Id) ON DELETE NO ACTION,
    CONSTRAINT CK_Maclar_FarkliTakim CHECK (EvSahibiId <> DeplasmanId)  -- takim kendisiyle oynayamaz
);
GO
CREATE INDEX IX_Maclar_Tarih ON dbo.Maclar(Tarih);
GO

/* ---------------------------------------------------------
   5) ILETISIM MESAJLARI (siteden gelen form kayitlari)
   --------------------------------------------------------- */
IF OBJECT_ID('dbo.IletisimMesajlari') IS NULL
CREATE TABLE dbo.IletisimMesajlari
(
    Id       INT IDENTITY(1,1) NOT NULL,
    AdSoyad  NVARCHAR(100)     NOT NULL,
    Email    NVARCHAR(150)     NOT NULL,
    Konu     NVARCHAR(200)     NULL,
    Mesaj    NVARCHAR(MAX)     NOT NULL,
    Tarih    DATETIME2(0)      NOT NULL CONSTRAINT DF_Mesaj_Tarih DEFAULT (SYSDATETIME()),
    Okundu   BIT               NOT NULL CONSTRAINT DF_Mesaj_Okundu DEFAULT (0),
    CONSTRAINT PK_IletisimMesajlari PRIMARY KEY (Id)
);
GO

/* ---------------------------------------------------------
   6) TEKNIK EKIP  (Kadro bolumunun alt kismi)
   Bagimsiz tablo - oyuncular ile karistirilmamali.
   --------------------------------------------------------- */
IF OBJECT_ID('dbo.TeknikEkip') IS NULL
CREATE TABLE dbo.TeknikEkip
(
    Id      INT IDENTITY(1,1) NOT NULL,
    Ad      NVARCHAR(60)      NOT NULL,
    Soyad   NVARCHAR(60)      NOT NULL,
    Gorev   NVARCHAR(80)      NOT NULL,   -- Teknik Direktor, Yardimci Antrenor...
    FotoUrl NVARCHAR(300)     NULL,
    SiraNo  INT               NOT NULL CONSTRAINT DF_TeknikEkip_Sira DEFAULT (0),
    Aktif   BIT               NOT NULL CONSTRAINT DF_TeknikEkip_Aktif DEFAULT (1),
    CONSTRAINT PK_TeknikEkip PRIMARY KEY (Id)
);
GO

/* ---------------------------------------------------------
   7) PUAN DURUMU
   Takimlar tablosuna FK ile bagli -> takim adi TEKRARLANMAZ (normalizasyon).
   Bir takimin bir sezonda tek satiri olur -> UNIQUE(TakimId, Sezon).
   Averaj ve Puan HESAPLANAN (computed) sutunlardir: elle girilmez,
   SQL Server bunlari diger sutunlardan otomatik uretir.
   --------------------------------------------------------- */
IF OBJECT_ID('dbo.PuanDurumu') IS NULL
CREATE TABLE dbo.PuanDurumu
(
    Id           INT IDENTITY(1,1) NOT NULL,
    TakimId      INT               NOT NULL,   -- FK -> Takimlar
    Sezon        NVARCHAR(20)      NOT NULL,   -- "2025-2026"
    Grup         NVARCHAR(50)      NULL,       -- "BAL 8. Grup"
    OynananMac   INT               NOT NULL CONSTRAINT DF_Puan_O DEFAULT (0),
    Galibiyet    INT               NOT NULL CONSTRAINT DF_Puan_G DEFAULT (0),
    Beraberlik   INT               NOT NULL CONSTRAINT DF_Puan_B DEFAULT (0),
    Maglubiyet   INT               NOT NULL CONSTRAINT DF_Puan_M DEFAULT (0),
    AtilanGol    INT               NOT NULL CONSTRAINT DF_Puan_AG DEFAULT (0),
    YenilenGol   INT               NOT NULL CONSTRAINT DF_Puan_YG DEFAULT (0),
    -- COMPUTED COLUMN: veri tekrarini onler, tutarsizlik imkansiz hale gelir
    Averaj  AS (AtilanGol - YenilenGol) PERSISTED,
    Puan    AS (Galibiyet * 3 + Beraberlik) PERSISTED,
    CONSTRAINT PK_PuanDurumu PRIMARY KEY (Id),
    CONSTRAINT FK_PuanDurumu_Takimlar
        FOREIGN KEY (TakimId) REFERENCES dbo.Takimlar(Id) ON DELETE CASCADE,
    CONSTRAINT UQ_PuanDurumu_TakimSezon UNIQUE (TakimId, Sezon)
);
GO

/* ---------------------------------------------------------
   8) GALERI
   Tur: 0 = Foto, 1 = Video
   --------------------------------------------------------- */
IF OBJECT_ID('dbo.GaleriOgeleri') IS NULL
CREATE TABLE dbo.GaleriOgeleri
(
    Id           INT IDENTITY(1,1) NOT NULL,
    Baslik       NVARCHAR(150)     NULL,
    DosyaUrl     NVARCHAR(300)     NOT NULL,
    KapakUrl     NVARCHAR(300)     NULL,   -- video icin onizleme gorseli
    Tur          TINYINT           NOT NULL CONSTRAINT DF_Galeri_Tur DEFAULT (0),
    SiraNo       INT               NOT NULL CONSTRAINT DF_Galeri_Sira DEFAULT (0),
    EklenmeTarihi DATETIME2(0)     NOT NULL CONSTRAINT DF_Galeri_Tarih DEFAULT (SYSDATETIME()),
    CONSTRAINT PK_GaleriOgeleri PRIMARY KEY (Id),
    CONSTRAINT CK_Galeri_Tur CHECK (Tur IN (0, 1))
);
GO

/* ---------------------------------------------------------
   9) SPONSORLAR
   Seviye: 0 = Ana Sponsor, 1 = Resmi Sponsor, 2 = Destekci
   --------------------------------------------------------- */
IF OBJECT_ID('dbo.Sponsorlar') IS NULL
CREATE TABLE dbo.Sponsorlar
(
    Id      INT IDENTITY(1,1) NOT NULL,
    Ad      NVARCHAR(120)     NOT NULL,
    LogoUrl NVARCHAR(300)     NULL,
    WebUrl  NVARCHAR(300)     NULL,
    Seviye  TINYINT           NOT NULL CONSTRAINT DF_Sponsor_Seviye DEFAULT (2),
    SiraNo  INT               NOT NULL CONSTRAINT DF_Sponsor_Sira DEFAULT (0),
    Aktif   BIT               NOT NULL CONSTRAINT DF_Sponsor_Aktif DEFAULT (1),
    CONSTRAINT PK_Sponsorlar PRIMARY KEY (Id),
    CONSTRAINT CK_Sponsor_Seviye CHECK (Seviye IN (0, 1, 2))
);
GO
