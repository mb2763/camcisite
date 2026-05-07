using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace By.Entities.Plasiyer {
    /// <summary>
    /// Site'de oluşan, PlasiyerWebConnect aracılığıyla Mikro'ya aktarılacak sipariş başlığı.
    /// PlasiyerWebConnect SiparisService.GetSiteSiparisList() bu tabloyu okur:
    ///   SELECT * FROM Siparis WHERE COALESCE(Ent,0)=0 AND COALESCE(Taslak,0)=0 ORDER BY EvrakNo
    /// Yani sadece Taslak=false (onaylanmış) ve Ent=0 (henüz aktarılmamış) kayıtlar aktarılır.
    /// Aktarım sonrası Ent=1, EntCode ve EntDate alanları PlasiyerWebConnect tarafından doldurulur.
    /// </summary>
    [Table("Siparis")]
    public class Siparis {
        [Key]
        public Guid? SipGuid { get; set; }

        /// <summary>
        /// True = taslak (henüz onaylanmamış, Mikro'ya gönderilmez).
        /// False = onaylanmış gerçek sipariş, Ent=0 ise PlasiyerWebConnect aktarımı yapar.
        /// Yeni kayıt default olarak taslak başlar.
        /// </summary>
        public bool Taslak { get; set; } = true;

        [StringLength(50)]
        public string CariKodu { get; set; } = string.Empty;

        [StringLength(255)]
        public string CariUnvan { get; set; } = string.Empty;

        /// <summary>
        /// Mikro sip_belgeno alanina yansitilir. Site Belge No (textbox) burada saklanir.
        /// </summary>
        [StringLength(100)]
        public string BelgeNo { get; set; } = string.Empty;

        public DateTime? Tarih { get; set; }
        public DateTime? TeslimTarihi { get; set; }

        [StringLength(50)]
        public string ProjeKodu { get; set; } = string.Empty;

        [StringLength(255)]
        public string ProjeAdi { get; set; } = string.Empty;

        [StringLength(50)]
        public string SomKodu { get; set; } = string.Empty;

        [StringLength(255)]
        public string SomAdi { get; set; } = string.Empty;

        [StringLength(50)]
        public string DepoKodu { get; set; } = string.Empty;

        [StringLength(100)]
        public string DepoAdi { get; set; } = string.Empty;

        public double BrutToplam { get; set; }
        public double IskontoToplam { get; set; }
        public double AraToplam { get; set; }
        public double KdvToplam { get; set; }
        public double GenelToplam { get; set; }

        [StringLength(500)]
        public string Aciklama1 { get; set; } = string.Empty;

        [StringLength(500)]
        public string Aciklama2 { get; set; } = string.Empty;

        [StringLength(50)]
        public string PerKodu { get; set; } = string.Empty;

        [StringLength(50)]
        public string SevkKodu { get; set; } = string.Empty;

        // Aktarım takibi (PlasiyerWebConnect tarafından güncellenir)
        public short Ent { get; set; }

        [StringLength(100)]
        public string EntCode { get; set; } = string.Empty;

        public DateTime? EntDate { get; set; }

        public int EvrakNo { get; set; }

        // SipTuru "TOP" (toptan) veya "PER" (perakende). PlasiyerWebConnect bu değere göre
        // App.config'deki SiparisEvrakSeriTop / SiparisEvrakSeriPer ayarını kullanır.
        [StringLength(20)]
        public string SipTuru { get; set; } = "TOP";
    }
}
