using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace By.Entities.Plasiyer {
    [Table("Teklif")]
    public class Teklif {
        [Key]
        public Guid? TekGuid { get; set; }

        [StringLength(50)]
        public string CariKodu { get; set; } = string.Empty;

        [StringLength(255)]
        public string CariUnvan { get; set; } = string.Empty;

        public DateTime? Tarih { get; set; }
        public DateTime? BaslangicTarihi { get; set; }
        public DateTime? GecerlilikTarihi { get; set; }

        [StringLength(50)]
        public string ProjeKodu { get; set; } = string.Empty;

        [StringLength(255)]
        public string ProjeAdi { get; set; } = string.Empty;

        [StringLength(50)]
        public string SomKodu { get; set; } = string.Empty;

        [StringLength(255)]
        public string SomAdi { get; set; } = string.Empty;

        public double BrutToplam { get; set; }
        public double IskontoToplam { get; set; }
        public double AraToplam { get; set; }
        public double KdvToplam { get; set; }
        public double GenelToplam { get; set; }

        [StringLength(1000)]
        public string Aciklama1 { get; set; } = string.Empty;

        [StringLength(50)]
        public string TemsilciKodu { get; set; } = string.Empty;

        public int OdemePlani { get; set; }
        public int EvrakNo { get; set; }

        public short Ent { get; set; }

        [StringLength(100)]
        public string EntCode { get; set; } = string.Empty;

        public DateTime? EntDate { get; set; }
    }
}
