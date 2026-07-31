using Balikesirspor.Web.Entities;
using Microsoft.EntityFrameworkCore;

namespace Balikesirspor.Web.Data;

/// <summary>
/// EF Core DbContext - veritabani ile C# nesneleri arasindaki koprü.
/// Database First: tablolar SQL script ile olusturulur, burada sadece eslestirme yapilir.
/// </summary>
public class BalikesirsporDbContext : DbContext
{
    public BalikesirsporDbContext(DbContextOptions<BalikesirsporDbContext> options)
        : base(options) { }

    // Her DbSet bir tabloya karsilik gelir
    public DbSet<Sayfa> Sayfalar => Set<Sayfa>();
    public DbSet<HaberKategori> HaberKategorileri => Set<HaberKategori>();
    public DbSet<Haber> Haberler => Set<Haber>();
    public DbSet<Pozisyon> Pozisyonlar => Set<Pozisyon>();
    public DbSet<Oyuncu> Oyuncular => Set<Oyuncu>();
    public DbSet<Takim> Takimlar => Set<Takim>();
    public DbSet<Mac> Maclar => Set<Mac>();
    public DbSet<IletisimMesaji> IletisimMesajlari => Set<IletisimMesaji>();
    public DbSet<TeknikEkipUyesi> TeknikEkip => Set<TeknikEkipUyesi>();
    public DbSet<PuanDurumu> PuanDurumu => Set<PuanDurumu>();
    public DbSet<GaleriOge> GaleriOgeleri => Set<GaleriOge>();
    public DbSet<Sponsor> Sponsorlar => Set<Sponsor>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        // ---------- SAYFALAR ----------
        mb.Entity<Sayfa>(e =>
        {
            e.ToTable("Sayfalar");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Slug).IsUnique();
            e.Property(x => x.Slug).HasMaxLength(50).IsRequired();
            e.Property(x => x.Baslik).HasMaxLength(150).IsRequired();
            e.Property(x => x.Icerik).IsRequired();
        });

        // ---------- HABER KATEGORI ----------
        mb.Entity<HaberKategori>(e =>
        {
            e.ToTable("HaberKategorileri");
            e.HasKey(x => x.Id);
            e.Property(x => x.Ad).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.Ad).IsUnique();
        });

        // ---------- HABER (N-1 Kategori) ----------
        mb.Entity<Haber>(e =>
        {
            e.ToTable("Haberler");
            e.HasKey(x => x.Id);
            e.Property(x => x.Baslik).HasMaxLength(200).IsRequired();
            e.Property(x => x.Ozet).HasMaxLength(500);
            e.Property(x => x.ResimUrl).HasMaxLength(300);

            e.HasOne(x => x.Kategori)          // Haber -> 1 Kategori
             .WithMany(k => k.Haberler)        // Kategori -> N Haber
             .HasForeignKey(x => x.KategoriId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ---------- POZISYON ----------
        mb.Entity<Pozisyon>(e =>
        {
            e.ToTable("Pozisyonlar");
            e.HasKey(x => x.Id);
            e.Property(x => x.Ad).HasMaxLength(50).IsRequired();
        });

        // ---------- OYUNCU (N-1 Pozisyon) ----------
        mb.Entity<Oyuncu>(e =>
        {
            e.ToTable("Oyuncular");
            e.HasKey(x => x.Id);
            e.Property(x => x.Ad).HasMaxLength(60).IsRequired();
            e.Property(x => x.Soyad).HasMaxLength(60).IsRequired();
            e.Property(x => x.Uyruk).HasMaxLength(50);
            e.Property(x => x.FotoUrl).HasMaxLength(300);

            // Hesaplanan property'ler tabloda sutun degil -> Ignore
            e.Ignore(x => x.TamAd);
            e.Ignore(x => x.Yas);

            e.HasOne(x => x.Pozisyon)
             .WithMany(p => p.Oyuncular)
             .HasForeignKey(x => x.PozisyonId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ---------- TAKIM ----------
        mb.Entity<Takim>(e =>
        {
            e.ToTable("Takimlar");
            e.HasKey(x => x.Id);
            e.Property(x => x.Ad).HasMaxLength(100).IsRequired();
            e.Property(x => x.LogoUrl).HasMaxLength(300);
        });

        // ---------- MAC (AYNI TABLOYA IKI FK) ----------
        // EF Core burada convention ile karar veremez. Iki iliskiyi de
        // acikca tanimlamak ZORUNLU. Cascade delete de kullanilamaz
        // (Takim silinince iki yoldan da Mac silinmeye calisilir -> cycle hatasi).
        mb.Entity<Mac>(e =>
        {
            e.ToTable("Maclar");
            e.HasKey(x => x.Id);
            e.Property(x => x.Stadyum).HasMaxLength(150);
            e.Ignore(x => x.SkorMetni);
            e.Ignore(x => x.SaatBelli);
            e.Ignore(x => x.SaatMetni);

            e.HasOne(x => x.EvSahibi)
             .WithMany(t => t.EvSahibiMaclari)
             .HasForeignKey(x => x.EvSahibiId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Deplasman)
             .WithMany(t => t.DeplasmanMaclari)
             .HasForeignKey(x => x.DeplasmanId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ---------- ILETISIM MESAJI ----------
        mb.Entity<IletisimMesaji>(e =>
        {
            e.ToTable("IletisimMesajlari");
            e.HasKey(x => x.Id);
            e.Property(x => x.AdSoyad).HasMaxLength(100).IsRequired();
            e.Property(x => x.Email).HasMaxLength(150).IsRequired();
            e.Property(x => x.Konu).HasMaxLength(200);
        });

        // ---------- TEKNIK EKIP ----------
        mb.Entity<TeknikEkipUyesi>(e =>
        {
            e.ToTable("TeknikEkip");
            e.HasKey(x => x.Id);
            e.Property(x => x.Ad).HasMaxLength(60).IsRequired();
            e.Property(x => x.Soyad).HasMaxLength(60).IsRequired();
            e.Property(x => x.Gorev).HasMaxLength(80).IsRequired();
            e.Property(x => x.FotoUrl).HasMaxLength(300);
            e.Ignore(x => x.TamAd);
        });

        // ---------- PUAN DURUMU (N-1 Takim) ----------
        mb.Entity<PuanDurumu>(e =>
        {
            e.ToTable("PuanDurumu");
            e.HasKey(x => x.Id);
            e.Property(x => x.Sezon).HasMaxLength(20).IsRequired();
            e.Property(x => x.Grup).HasMaxLength(50);

            // Bir takimin ayni sezonda iki satiri olamaz
            e.HasIndex(x => new { x.TakimId, x.Sezon }).IsUnique();

            // COMPUTED COLUMN: deger DB'de uretilir.
            // ValueGeneratedOnAddOrUpdate + Never demek: EF yazmaya CALISMAZ, sadece okur.
            // Bu satirlari yazmazsan "cannot insert into computed column" hatasi alirsin.
            e.Property(x => x.Averaj)
             .HasComputedColumnSql("[AtilanGol] - [YenilenGol]", stored: true)
             .ValueGeneratedOnAddOrUpdate();
            e.Property(x => x.Puan)
             .HasComputedColumnSql("[Galibiyet] * 3 + [Beraberlik]", stored: true)
             .ValueGeneratedOnAddOrUpdate();

            e.HasOne(x => x.Takim)
             .WithMany(t => t.PuanDurumlari)
             .HasForeignKey(x => x.TakimId)
             .OnDelete(DeleteBehavior.Cascade);   // tek yol oldugu icin cascade guvenli
        });

        // ---------- GALERI ----------
        mb.Entity<GaleriOge>(e =>
        {
            e.ToTable("GaleriOgeleri");
            e.HasKey(x => x.Id);
            e.Property(x => x.Baslik).HasMaxLength(150);
            e.Property(x => x.DosyaUrl).HasMaxLength(300).IsRequired();
            e.Property(x => x.KapakUrl).HasMaxLength(300);
            // enum -> DB'de TINYINT olarak saklanir
            e.Property(x => x.Tur).HasConversion<byte>();
        });

        // ---------- SPONSOR ----------
        mb.Entity<Sponsor>(e =>
        {
            e.ToTable("Sponsorlar");
            e.HasKey(x => x.Id);
            e.Property(x => x.Ad).HasMaxLength(120).IsRequired();
            e.Property(x => x.LogoUrl).HasMaxLength(300);
            e.Property(x => x.WebUrl).HasMaxLength(300);
            e.Property(x => x.Seviye).HasConversion<byte>();
            e.Ignore(x => x.SeviyeAdi);
        });
    }
}
