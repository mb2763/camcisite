using System.ComponentModel.DataAnnotations;

namespace By.Entities.Ayarlar;
public class SmsAyar {
    [Key] public Guid? Id { get; set; }
    [StringLength(50)] public string KullaniciKodu { get; set; }
    [StringLength(250)] public string Sifre { get; set; }
    [StringLength(50)] public string Baslik { get; set; }
    [StringLength(250)] public string GunderimUrl { get; set; }
    [StringLength(250)] public string RaporUrl { get; set; }
}
