using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace By.Entities.Plasiyer {
    [Table("CariHesap")]
    public class Cari {
        [Key]
        public Guid? CariGuid { get; set; }

        [StringLength(50)]
        public string CariKodu { get; set; } = string.Empty;

        [StringLength(255)]
        public string CariUnvan { get; set; } = string.Empty;

        [StringLength(255)]
        public string CariUnvan2 { get; set; } = string.Empty;

        [StringLength(100)]
        public string VergiDaire { get; set; } = string.Empty;

        [StringLength(50)]
        public string VergiNo { get; set; } = string.Empty;

        [StringLength(20)]
        public string CepNo { get; set; } = string.Empty;

        [StringLength(100)]
        public string Mail { get; set; } = string.Empty;

        [StringLength(255)]
        public string Adres1 { get; set; } = string.Empty;

        [StringLength(255)]
        public string Adres2 { get; set; } = string.Empty;

        [StringLength(100)]
        public string Il { get; set; } = string.Empty;

        [StringLength(50)]
        public string TemsilciKodu { get; set; } = string.Empty;

        [StringLength(255)]
        public string TemsilciAdi { get; set; } = string.Empty;

        [StringLength(100)]
        public string BolgeAdi { get; set; } = string.Empty;

        [StringLength(100)]
        public string GrupAdi { get; set; } = string.Empty;

        public double RiskLimit { get; set; }

        [StringLength(100)]
        public string SektorAdi { get; set; } = string.Empty;

        [StringLength(50)]
        public string IskontoKodu { get; set; } = string.Empty;

        public int SatisFiyatListeNo { get; set; }

        public int DovizCinsi { get; set; }

        [StringLength(255)]
        public string Yetkili { get; set; } = string.Empty;

        // === Aktarim takibi (PlasiyerWebConnect tarafindan yonetilir) ===
        // Site'den olusturulan kayit Ent=0; Mikro'ya aktarildiginda Ent=1 yapilir,
        // EntCode = Mikro tarafinda olusan cari_kod, EntDate = aktarim zamani.
        // Aktarim sonrasi CariKodu da EntCode ile guncellenir (Mikro'daki gercek kod ile eslesir).
        public short Ent { get; set; }

        [StringLength(100)]
        public string EntCode { get; set; } = string.Empty;

        public DateTime? EntDate { get; set; }

        [StringLength(100)]
        public string KayitEden { get; set; } = string.Empty;

        public DateTime KayitTarihi { get; set; } = DateTime.Now;
    }
}
