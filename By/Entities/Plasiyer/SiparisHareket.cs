using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace By.Entities.Plasiyer {
    /// <summary>
    /// Sipariş kalemleri. PlasiyerWebConnect SiparisService.GetSiteSiparisHareketList() bu tabloyu okur:
    ///   SELECT * FROM SiparisHareket WHERE 1=1 AND SipGuid = '...'
    /// </summary>
    [Table("SiparisHareket")]
    public class SiparisHareket {
        [Key]
        public Guid? SipHrGuid { get; set; }

        public Guid? SipGuid { get; set; }

        [StringLength(50)]
        public string StokKodu { get; set; } = string.Empty;

        [StringLength(255)]
        public string StokAdi { get; set; } = string.Empty;

        [StringLength(20)]
        public string StokBirim { get; set; } = string.Empty;

        public short BirimPntr { get; set; }

        public double Miktar { get; set; }
        public double Fiyat { get; set; }
        public double BrutTutar { get; set; }
        public double Iskonto1 { get; set; }
        public double Iskonto2 { get; set; }
        public double Iskonto3 { get; set; }
        public double AraTutar { get; set; }
        public double Kdv { get; set; }
        public double Tutar { get; set; }

        [StringLength(10)]
        public string Doviz { get; set; } = string.Empty;

        [StringLength(500)]
        public string Aciklama1 { get; set; } = string.Empty;

        [StringLength(500)]
        public string Aciklama2 { get; set; } = string.Empty;

        [StringLength(50)]
        public string ProjeKodu { get; set; } = string.Empty;

        [StringLength(255)]
        public string ProjeAdi { get; set; } = string.Empty;

        [StringLength(50)]
        public string SomKodu { get; set; } = string.Empty;

        [StringLength(255)]
        public string SomAdi { get; set; } = string.Empty;

        public bool KdvDahilmi { get; set; } = false;
        public double KdvTutar { get; set; } = 0;

        // CamciSite cam siparis ozel alanlari.
        // PlasiyerWebConnect bu satiri okuyup Mikro SIPARISLER tarafinda
        //   sip_HareketGrupKodu1 = "BoyxEn"   (orn. "100x250")
        //   sip_HareketGrupKodu2 = Pozisyon  (orn. "1")
        // alanlarina yazar.
        public double En { get; set; }
        public double Boy { get; set; }
        public int Pozisyon { get; set; }

        // Cam parca sayisi (kalem basina kac adet uretilecek). Mikro aktariminda lazim.
        public int Adet { get; set; } = 1;

        // Satir basina sabit ek ucret (urunlere eklenen masraf — Tutar'a dahildir).
        public double EkUcret { get; set; }
    }
}
