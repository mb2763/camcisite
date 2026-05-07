using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace By.Entities.Personeller;

[Table("Personel")]
public class Personel {
    [Key] public Guid? Id { get; set; } 
    [StringLength(50)] public string Subesi { get; set; } 
    [DefaultValue(1)] public bool Aktif { get; set; }
   
    [StringLength(50)] public string Kodu { get; set; }
    [StringLength(50)] public string AdiSoyadi { get; set; } 
    [StringLength(50)] public string CepTel { get; set; }
    [StringLength(50)] public string Tel2 { get; set; }
    [StringLength(250)] public string Adres { get; set; } 
   
    [StringLength(250)] public string Aciklama { get; set; }
    [StringLength(250)] public string Referans { get; set; }

    [DefaultValue(1)] public bool Evli { get; set; }
    [StringLength(50)] public string TcNo { get; set; }
    public DateTime? DogumTarihi { get; set; }
    [StringLength(50)] public string Meslek { get; set; }
 
    public Personel() {
        Aktif = true;
        
        Id = Guid.Empty;
        TcNo = ""; 
        
        AdiSoyadi = "";
        CepTel = "";
        Tel2 = "";
        Adres = "";
        Adres = "";
        Aciklama = "";
        Referans = "";
        Meslek = ""; 
    }
}
