using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace By.Entities.Plasiyer {
    /// <summary>
    /// Fatura kalemleri. PlasiyerWebConnect FaturaService bu tabloyu okur ve
    /// Mikro'ya aktarirken her satiri ayri bir FATURALAR kaydi olarak yazar.
    /// </summary>
    [Table("FaturaHareket")]
    public class FaturaHareket {
        [Key]
        public Guid? FatHrGuid { get; set; }

        public Guid? FatGuid { get; set; }

        [StringLength(50)]
        public string StokKodu { get; set; } = string.Empty;

        [StringLength(255)]
        public string StokAdi { get; set; } = string.Empty;

        [StringLength(20)]
        public string StokBirim { get; set; } = string.Empty;

        public short BirimPntr { get; set; } = 1;

        public double Miktar { get; set; }
        public double Fiyat { get; set; }
        public double BrutTutar { get; set; }
        public double Iskonto1 { get; set; }
        public double Iskonto2 { get; set; }
        public double Iskonto3 { get; set; }
        public double AraTutar { get; set; }
        public double Kdv { get; set; }      // KDV %
        public double KdvTutar { get; set; }
        public double Tutar { get; set; }    // Net tutar (KDV dahil)

        [StringLength(10)]
        public string Doviz { get; set; } = "TL";

        [StringLength(500)]
        public string Aciklama1 { get; set; } = string.Empty;

        [StringLength(500)]
        public string Aciklama2 { get; set; } = string.Empty;

        [StringLength(50)]
        public string ProjeKodu { get; set; } = string.Empty;

        [StringLength(50)]
        public string SomKodu { get; set; } = string.Empty;

        public bool KdvDahilmi { get; set; } = false;

        // Satir basina sabit ek ucret (cam siparisinden gelir, Tutar'a dahildir).
        public double EkUcret { get; set; }
    }
}
