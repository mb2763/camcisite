
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace By.Entities.Ayarlar;
[Table("Ayar")]
public class Ayar {
    [Key] public Guid? Id { get; set; }
    [StringLength(50)] public string Modul { get; set; }
    [StringLength(50)] public string Grup { get; set; }
    [StringLength(50)] public string Kodu { get; set; }
    public bool Kontrol { get; set; }
    [StringLength(250)] public string Aciklama { get; set; }
    [StringLength(250)] public string Deger1 { get; set; }
    [StringLength(250)] public string Deger2 { get; set; }
    [StringLength(250)] public string Deger3 { get; set; }

}
