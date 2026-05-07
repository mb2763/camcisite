using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace By.Entities.Plasiyer {
    [Table("Stok")]
    public class Stok {
        [Key]
        public Guid? StokGuid { get; set; }

        [StringLength(50)]
        public string StokKodu { get; set; } = string.Empty;

        [StringLength(255)]
        public string StokAdi { get; set; } = string.Empty;

        [StringLength(100)]
        public string StokCinsi { get; set; } = string.Empty;

        [StringLength(255)]
        public string StokYabanciIsim { get; set; } = string.Empty;

        [StringLength(20)]
        public string StokBirim { get; set; } = string.Empty;

        [StringLength(20)]
        public string Birim2 { get; set; } = string.Empty;

        public double Birim2KatSayi { get; set; }

        [StringLength(20)]
        public string Birim3 { get; set; } = string.Empty;

        public double Birim3KatSayi { get; set; }

        [StringLength(20)]
        public string Birim4 { get; set; } = string.Empty;

        public double Birim4KatSayi { get; set; }

        [StringLength(50)]
        public string DovizIsim { get; set; } = string.Empty;

        [StringLength(10)]
        public string Doviz { get; set; } = string.Empty;

        public int Kdv { get; set; }

        [StringLength(50)]
        public string Barkodu { get; set; } = string.Empty;

        [StringLength(50)]
        public string SaticiKodu { get; set; } = string.Empty;

        public double DepoMiktar { get; set; }
    }
}
