 
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; 

namespace By.Entities.Ayarlar;

[Table("YetkiAdi")]
public class YetkiAdi {
    [Key] public Guid? Id { get; set; }
    [StringLength(50)] public string Modul { get; set; } 
    [StringLength(50)] public string Kodu { get; set; } 
    [StringLength(100)] public string Aciklama { get; set; } 

}
