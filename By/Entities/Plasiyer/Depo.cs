using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace By.Entities.Plasiyer {
    [Table("Depo")]
    public class Depo {
        [Key]
        public Guid? DepoGuid { get; set; }

        public int DepoKodu { get; set; }

        [StringLength(100)]
        public string DepoAdi { get; set; } = string.Empty;
    }
}
