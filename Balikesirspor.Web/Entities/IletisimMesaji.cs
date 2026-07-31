using System.ComponentModel.DataAnnotations;

namespace Balikesirspor.Web.Entities;

public class IletisimMesaji
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(100)]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = null!;

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Gecerli bir e-posta giriniz.")]
    [StringLength(150)]
    public string Email { get; set; } = null!;

    [StringLength(200)]
    public string? Konu { get; set; }

    [Required(ErrorMessage = "Mesaj zorunludur.")]
    public string Mesaj { get; set; } = null!;

    public DateTime Tarih { get; set; }
    public bool Okundu { get; set; }
}
