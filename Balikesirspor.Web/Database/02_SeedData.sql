/* =========================================================
   GERÇEK VERİ — 2026-27 sezonu
   Kaynaklar:
     · Fikstür / puan durumu : sporzip.com/balikesirspor
     · İletişim bilgileri    : balikesirsporstore.com/sayfa/iletisim
     · İsim & göğüs sponsoru : TFF kulüp kaydı (NEV SAĞLIK GRUBU BALIKESİRSPOR)
     · Stadyum / kuruluş     : Wikipedia — Balıkesirspor
   Not: Maç saatleri TFF tarafından hafta hafta açıklandığı için
        NULL yerine 00:00 bırakıldı; site bunları "—" olarak gösterir.
   ========================================================= */
USE BalikesirsporDb;
GO

/* ---------- Sayfa metinleri ---------- */
DELETE FROM dbo.Sayfalar;
DBCC CHECKIDENT ('dbo.Sayfalar', RESEED, 0);
GO

INSERT INTO dbo.Sayfalar (Slug, Baslik, Icerik) VALUES
('kulup', N'Kırmızı-beyazlı yolculuk',
 N'Balıkesirspor 6 Haziran 1966''da kuruldu ve 1967-68 sezonunda profesyonel liglerde mücadele etmeye başladı. İlk resmî maçını 20 Ağustos 1967''de Malatyaspor karşısında 3-1 kazandı.
Kulüp ilk şampiyonluğunu 1974-75 sezonunda elde ederek Türkiye 1. Ligi''ne yükseldi. 2013-14 sezonunda TFF 1. Lig''i ikinci sırada tamamlayarak 39 yıl sonra yeniden Süper Lig''e çıktı.
Bugün TFF 3. Lig''de mücadele eden kulüp, 15.800 kişilik Balıkesir Atatürk Stadyumu''nda ev sahipliği yapıyor.'),

('hakkimizda', N'Hakkımızda',
 N'Balıkesirspor, Balıkesir şehrini temsil eden kırmızı-beyaz renkli futbol kulübüdür. Şehrin spor kültürünün en önemli parçalarından biri olan kulüp, altyapıdan yetişen oyuncularıyla da öne çıkmaktadır.
Bu metin yönetim panelinden güncellenebilir.'),

('iletisim', N'İletişim',
 N'Adres: Gümüşçeşme Mah. Eski Kepsut Yolu, Ali Hikmet Paşa Tesisleri Yanı, Balıkesirspor Tesisleri, Balıkesir
Telefon: 0 (266) 239 12 35
E-posta: info@balikesirspor.com.tr
Stadyum: Balıkesir Atatürk Stadyumu (15.800 kişilik)
Mağaza: Bahçelievler Mah. Atatürk Cad. No:2/A, Altıeylül / Balıkesir — 0 (266) 243 19 66');
GO

/* ---------- Takımlar: 2026-27 TFF 3. Lig 2. Grup (18 takım) ---------- */
DELETE FROM dbo.PuanDurumu;
DELETE FROM dbo.Maclar;
DELETE FROM dbo.Takimlar;
DBCC CHECKIDENT ('dbo.Takimlar', RESEED, 0);
GO

INSERT INTO dbo.Takimlar (Ad, LogoUrl) VALUES
(N'1922 Akşehir SK', NULL),
(N'Alanya 1221 FSK', NULL),
(N'Altay', NULL),
(N'Ayvalıkgücü Belediyespor', NULL),
(N'Balıkesirspor', NULL),
(N'Bigaspor', NULL),
(N'Bucaspor 1928', NULL),
(N'Bursa Nilüfer FK', NULL),
(N'Bursa Yıldırımspor', NULL),
(N'Denizli İdman Yurdu', NULL),
(N'Eskişehir Anadolu SF', NULL),
(N'Eskişehirspor', NULL),
(N'Etimesgut SK', NULL),
(N'Karşıyaka', NULL),
(N'Kepezspor', NULL),
(N'Söke 1970 SK', NULL),
(N'Tire 2021 FK', NULL),
(N'Uşakspor', NULL);
GO

/* ---------- Fikstür: Balıkesirspor'un 34 maçı ---------- */
INSERT INTO dbo.Maclar (EvSahibiId, DeplasmanId, Tarih, Stadyum, Hafta, EvSkor, DeplasmanSkor, Oynandi) VALUES
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Bucaspor 1928'), '2026-09-06T00:00:00', N'Balıkesir Atatürk Stadyumu', 1, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Alanya 1221 FSK'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), '2026-09-13T00:00:00', NULL, 2, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Uşakspor'), '2026-09-20T00:00:00', N'Balıkesir Atatürk Stadyumu', 3, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Eskişehirspor'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), '2026-09-27T00:00:00', NULL, 4, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Bigaspor'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), '2026-10-04T00:00:00', NULL, 5, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'1922 Akşehir SK'), '2026-10-11T00:00:00', N'Balıkesir Atatürk Stadyumu', 6, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Etimesgut SK'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), '2026-10-18T00:00:00', NULL, 7, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Altay'), '2026-10-25T00:00:00', N'Balıkesir Atatürk Stadyumu', 8, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Bursa Yıldırımspor'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), '2026-11-01T00:00:00', NULL, 9, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Tire 2021 FK'), '2026-11-07T00:00:00', N'Balıkesir Atatürk Stadyumu', 10, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Kepezspor'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), '2026-11-11T00:00:00', NULL, 11, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Eskişehir Anadolu SF'), '2026-11-15T00:00:00', N'Balıkesir Atatürk Stadyumu', 12, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Ayvalıkgücü Belediyespor'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), '2026-11-22T00:00:00', NULL, 13, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Söke 1970 SK'), '2026-11-29T00:00:00', N'Balıkesir Atatürk Stadyumu', 14, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Denizli İdman Yurdu'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), '2026-12-06T00:00:00', NULL, 15, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Karşıyaka'), '2026-12-13T00:00:00', N'Balıkesir Atatürk Stadyumu', 16, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Bursa Nilüfer FK'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), '2026-12-20T00:00:00', NULL, 17, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Bucaspor 1928'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), '2027-01-17T00:00:00', NULL, 18, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Alanya 1221 FSK'), '2027-01-24T00:00:00', N'Balıkesir Atatürk Stadyumu', 19, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Uşakspor'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), '2027-01-31T00:00:00', NULL, 20, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Eskişehirspor'), '2027-02-06T00:00:00', N'Balıkesir Atatürk Stadyumu', 21, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Bigaspor'), '2027-02-10T00:00:00', N'Balıkesir Atatürk Stadyumu', 22, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'1922 Akşehir SK'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), '2027-02-14T00:00:00', NULL, 23, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Etimesgut SK'), '2027-02-21T00:00:00', N'Balıkesir Atatürk Stadyumu', 24, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Altay'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), '2027-02-28T00:00:00', NULL, 25, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Bursa Yıldırımspor'), '2027-03-07T00:00:00', N'Balıkesir Atatürk Stadyumu', 26, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Tire 2021 FK'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), '2027-03-13T00:00:00', NULL, 27, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Kepezspor'), '2027-03-17T00:00:00', N'Balıkesir Atatürk Stadyumu', 28, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Eskişehir Anadolu SF'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), '2027-03-21T00:00:00', NULL, 29, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Ayvalıkgücü Belediyespor'), '2027-03-28T00:00:00', N'Balıkesir Atatürk Stadyumu', 30, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Söke 1970 SK'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), '2027-04-04T00:00:00', NULL, 31, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Denizli İdman Yurdu'), '2027-04-11T00:00:00', N'Balıkesir Atatürk Stadyumu', 32, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Karşıyaka'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), '2027-04-18T00:00:00', NULL, 33, NULL, NULL, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), (SELECT Id FROM dbo.Takimlar WHERE Ad = N'Bursa Nilüfer FK'), '2027-04-24T00:00:00', N'Balıkesir Atatürk Stadyumu', 34, NULL, NULL, 0);
GO

/* ---------- Puan durumu ----------
   2026-27 sezonu 6 Eylül 2026'da başlıyor; bugün itibarıyla hiçbir maç
   oynanmadı. Bu yüzden tüm değerler 0. Averaj ve Puan sütunları
   COMPUTED olduğu için INSERT'e dahil EDİLMEZ. */
INSERT INTO dbo.PuanDurumu (TakimId, Sezon, Grup, OynananMac, Galibiyet, Beraberlik, Maglubiyet, AtilanGol, YenilenGol) VALUES
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'1922 Akşehir SK'), N'2026-2027', N'TFF 3. Lig 2. Grup', 0, 0, 0, 0, 0, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Alanya 1221 FSK'), N'2026-2027', N'TFF 3. Lig 2. Grup', 0, 0, 0, 0, 0, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Altay'), N'2026-2027', N'TFF 3. Lig 2. Grup', 0, 0, 0, 0, 0, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Ayvalıkgücü Belediyespor'), N'2026-2027', N'TFF 3. Lig 2. Grup', 0, 0, 0, 0, 0, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Balıkesirspor'), N'2026-2027', N'TFF 3. Lig 2. Grup', 0, 0, 0, 0, 0, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Bigaspor'), N'2026-2027', N'TFF 3. Lig 2. Grup', 0, 0, 0, 0, 0, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Bucaspor 1928'), N'2026-2027', N'TFF 3. Lig 2. Grup', 0, 0, 0, 0, 0, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Bursa Nilüfer FK'), N'2026-2027', N'TFF 3. Lig 2. Grup', 0, 0, 0, 0, 0, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Bursa Yıldırımspor'), N'2026-2027', N'TFF 3. Lig 2. Grup', 0, 0, 0, 0, 0, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Denizli İdman Yurdu'), N'2026-2027', N'TFF 3. Lig 2. Grup', 0, 0, 0, 0, 0, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Eskişehir Anadolu SF'), N'2026-2027', N'TFF 3. Lig 2. Grup', 0, 0, 0, 0, 0, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Eskişehirspor'), N'2026-2027', N'TFF 3. Lig 2. Grup', 0, 0, 0, 0, 0, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Etimesgut SK'), N'2026-2027', N'TFF 3. Lig 2. Grup', 0, 0, 0, 0, 0, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Karşıyaka'), N'2026-2027', N'TFF 3. Lig 2. Grup', 0, 0, 0, 0, 0, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Kepezspor'), N'2026-2027', N'TFF 3. Lig 2. Grup', 0, 0, 0, 0, 0, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Söke 1970 SK'), N'2026-2027', N'TFF 3. Lig 2. Grup', 0, 0, 0, 0, 0, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Tire 2021 FK'), N'2026-2027', N'TFF 3. Lig 2. Grup', 0, 0, 0, 0, 0, 0),
((SELECT Id FROM dbo.Takimlar WHERE Ad = N'Uşakspor'), N'2026-2027', N'TFF 3. Lig 2. Grup', 0, 0, 0, 0, 0, 0);
GO
/* ---------- Kategoriler ve pozisyonlar ---------- */
IF NOT EXISTS (SELECT 1 FROM dbo.HaberKategorileri)
INSERT INTO dbo.HaberKategorileri (Ad) VALUES
(N'Kulüp'), (N'Maç Önizleme'), (N'Maç Sonucu'), (N'Transfer'), (N'Altyapı');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Pozisyonlar)
INSERT INTO dbo.Pozisyonlar (Ad, SiraNo) VALUES
(N'Kaleci', 1), (N'Defans', 2), (N'Orta Saha', 3), (N'Forvet', 4);
GO

/* ---------- Sponsorlar ----------
   Doğrulanabilen sponsorlar. Kulübün TFF'deki resmî adı
   "NEV SAĞLIK GRUBU BALIKESİRSPOR" — isim + forma göğüs sponsoru.
   Diğer sponsorlar için yönetim panelinden ekleme yapılmalıdır. */
DELETE FROM dbo.Sponsorlar;
DBCC CHECKIDENT ('dbo.Sponsorlar', RESEED, 0);
GO

INSERT INTO dbo.Sponsorlar (Ad, LogoUrl, WebUrl, Seviye, SiraNo, Aktif) VALUES
(N'Nev Sağlık Grubu', NULL, N'https://www.nevsaglikgrubu.com', 0, 1, 1),
(N'Balıkesirspor Store', NULL, N'https://balikesirsporstore.com', 1, 2, 1);
GO

/* ---------- Galeri ----------
   BOŞ BIRAKILDI. Kulübün fotoğrafları telif hakkına tabidir;
   projeye kopyalanmadı. Kendi çektiğin veya kulüpten izin aldığın
   görselleri wwwroot/img altına koyup panelden ekle.
   Site, galeri boşken bölümü "içerik eklenmemiş" mesajıyla gösterir. */

/* ---------- Haberler ----------
   BOŞ BIRAKILDI. Kulübün haber metinleri telif hakkına tabidir.
   Yönetim panelinden kendi haberlerini gir. */

/* ---------- Oyuncular ve teknik ekip ----------
   BOŞ BIRAKILDI. 2026-27 kadrosunu doğrulanabilir bir kaynaktan
   teyit edemedim (Wikipedia kadrosu Kasım 2024 tarihli, güncel değil).
   Uydurma isim girmemek için boş bırakıldı — panelden gir. */
