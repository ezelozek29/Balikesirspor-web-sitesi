namespace Balikesirspor.Web.Entities;

public enum SponsorSeviyesi : byte
{
    AnaSponsor = 0,
    ResmiSponsor = 1,
    Destekci = 2
}

public class Sponsor
{
    public int Id { get; set; }
    public string Ad { get; set; } = null!;
    public string? LogoUrl { get; set; }
    public string? WebUrl { get; set; }
    public SponsorSeviyesi Seviye { get; set; }
    public int SiraNo { get; set; }
    public bool Aktif { get; set; }

    public string SeviyeAdi => Seviye switch
    {
        SponsorSeviyesi.AnaSponsor   => "Ana Sponsor",
        SponsorSeviyesi.ResmiSponsor => "Resmî Sponsor",
        _                            => "Destekçi"
    };
}
