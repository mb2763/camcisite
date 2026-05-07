using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace By.Entities.Geneller;

[Table("Gorev")]
public class Gorev {
    [Key] public Guid? Id { get; set; }
    [StringLength(50)] public string Kodu { get; set; }
    [DefaultValue(1)] public bool Aktif { get; set; }
    public Gorev() {
        Id = Guid.Empty; 
        Kodu = "";
        Aktif = true;
    }
}
