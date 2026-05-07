using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace By.Entities.Plasiyer {
    [Table("Kasa")]
    public class Kasa {
        [Key]
        public Guid? KasaGuid { get; set; }

        [StringLength(50)]
        public string KasaKodu { get; set; } = string.Empty;

        [StringLength(255)]
        public string KasaAdi { get; set; } = string.Empty;

        [StringLength(10)]
        public string Doviz { get; set; } = string.Empty;

        [StringLength(50)]
        public string KasaTipi { get; set; } = string.Empty;
    }
}
