using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace By.Entities.Plasiyer {
    /// <summary>
    /// Site'de oluşan, PlasiyerWebConnect aracılığıyla Mikro'ya aktarılacak fatura başlığı.
    /// Cam siparişleri "Faturala" butonuyla bu tabloya yazılır (Ent=0).
    /// V17 Aktarım Programı bu tabloyu okur ve Mikro FATURALAR tablosuna yazar.
    /// </summary>
    [Table("Fatura")]
    public class Fatura {
        [Key]
        public Guid? FatGuid { get; set; }

        [StringLength(50)]
        public string FaturaNo { get; set; } = string.Empty;

        [StringLength(20)]
        public string EvrakSeri { get; set; } = string.Empty;

        public int EvrakSira { get; set; }

        [StringLength(50)]
        public string CariKodu { get; set; } = string.Empty;

        [StringLength(255)]
        public string CariUnvan { get; set; } = string.Empty;

        public DateTime Tarih { get; set; } = DateTime.Today;

        [StringLength(100)]
        public string BelgeNo { get; set; } = string.Empty;

        [StringLength(50)]
        public string ProjeKodu { get; set; } = string.Empty;

        [StringLength(50)]
        public string SomKodu { get; set; } = string.Empty;

        [StringLength(50)]
        public string DepoKodu { get; set; } = string.Empty;

        [StringLength(50)]
        public string PerKodu { get; set; } = string.Empty;

        public double BrutToplam { get; set; }
        public double IskontoToplam { get; set; }
        public double AraToplam { get; set; }
        public double KdvToplam { get; set; }
        public double GenelToplam { get; set; }

        [StringLength(500)]
        public string Aciklama1 { get; set; } = string.Empty;

        [StringLength(500)]
        public string Aciklama2 { get; set; } = string.Empty;

        // Hangi siparise karsilik faturalandi (izlenebilirlik icin)
        public Guid? KaynakSipGuid { get; set; }

        [StringLength(50)]
        public string KaynakSipNo { get; set; } = string.Empty;

        // Aktarim takibi (V17 PlasiyerWebConnect tarafindan guncellenir)
        public short Ent { get; set; }

        [StringLength(100)]
        public string EntCode { get; set; } = string.Empty;

        public DateTime? EntDate { get; set; }

        // FaturaTuru: "Satis" / "Iade" vb.
        [StringLength(20)]
        public string FaturaTuru { get; set; } = "Satis";

        public bool KdvDahilmi { get; set; } = false;

        // Audit
        [StringLength(100)]
        public string KayitEden { get; set; } = string.Empty;
        public DateTime KayitTarihi { get; set; } = DateTime.Now;

        // Soft delete (fiziksel silme yapilmaz - listede saklanir, filtre ile gosterilir)
        public bool Silindi { get; set; }

        [StringLength(100)]
        public string? SilenKullanici { get; set; }
        public DateTime? SilmeTarihi { get; set; }
    }
}
