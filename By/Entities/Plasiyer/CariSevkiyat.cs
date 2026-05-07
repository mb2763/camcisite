using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace By.Entities.Plasiyer {
    [Table("CariSevkiyatAdresleri")]
    public class CariSevkiyat {
        [Key]
        public Guid? SevkGuid { get; set; }

        [StringLength(50)]
        public string SevkCariKod { get; set; } = string.Empty;

        [StringLength(50)]
        public string SevkKodu { get; set; } = string.Empty;

        [StringLength(500)]
        public string SevkAciklama { get; set; } = string.Empty;

        [StringLength(100)]
        public string SevkSehir { get; set; } = string.Empty;

        [StringLength(20)]
        public string SevkPostaKodu { get; set; } = string.Empty;
    }
}
