
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace By.Entities.Kullanicilar;

[Table("KullaniciIzin")]
public class KullaniciIzin {
    [Key] public Guid? Id { get; set; }
    public Guid? YetId { get; set; }
    public Guid? KulId { get; set; }
    [DefaultValueAttribute((0))] public bool Durum { get; set; }
}
