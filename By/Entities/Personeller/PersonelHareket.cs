using By.QueryBuilder.Attributes;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace By.Entities.Personeller;
 
[Table("PersonelHareket")]
public class PersonelHareket {
    [Key] public Guid? Id { get; set; }
    public Guid? PerId { get; set; }
    [Ignore] 
    [StringLength(50)] public string AdiSoyadi { get; set; }
    public DateTime? Tarihi { get; set; }
    [StringLength(50)] public string IslemTuru { get; set; }
    [DefaultValue(0)] public double GirisTutar { get; set; }
    [DefaultValue(0)] public double CikisTutar { get; set; }
    [StringLength(250)] public string Aciklama { get; set; }
    // 0 Cikis 1 Giris
    [DefaultValue(0)] public double Tipi { get; set; }
    [DefaultValue(0)] public double Tutar { get; set; }
    [Ignore] public double Bakiye { get; set; }

    [Ignore]
    [StringLength(50)]
    public string TipAdi {
        get {
            if (Tipi == 1) {
                return "Giris";
            } else {
                return "Cikis";
            }
        }
    }
    [Ignore]
    [StringLength(50)]
    public double TutarDurum {
        get {
            return GirisTutar - CikisTutar;
        }
    } 
    public PersonelHareket Clone() {
        return (PersonelHareket)MemberwiseClone();
    }
}
public enum PersonelHareketTipi {
    Cikis,
    Giris,
}