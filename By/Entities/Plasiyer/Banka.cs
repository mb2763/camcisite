using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace By.Entities.Plasiyer {
    [Table("Banka")]
    public class Banka {
        [Key]
        public Guid? BankaGuid { get; set; }

        [StringLength(50)]
        public string BankaKodu { get; set; } = string.Empty;

        [StringLength(255)]
        public string BankaAdi { get; set; } = string.Empty;

        [StringLength(10)]
        public string Doviz { get; set; } = string.Empty;
    }
}
