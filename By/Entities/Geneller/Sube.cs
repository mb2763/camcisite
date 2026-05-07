using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace By.Entities.Geneller;

[Table("Sube")]
public class Sube {
    [Key] public Guid? Id { get; set; } 
    [StringLength(50)] public string Subesi { get; set; }  
    [DefaultValue(1)] public bool Aktif { get; set; }
    public Sube() {
        Id = Guid.Empty;  
        Subesi = "";
       
    }
}
