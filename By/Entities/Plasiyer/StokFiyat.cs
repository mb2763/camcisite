using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace By.Entities.Plasiyer {
    /// <summary>
    /// Stok satis fiyat listesi. PlasiyerWebConnect Mikro STOK_SATIS_FIYAT_LISTELERI'nden ceker.
    /// Insert SQL: INSERT INTO dbo.StokFiyat (StokGuid, StokKodu, CariKodu, Fiyat, OdemeKodu, BirimPntr, Birim, IskKodu)
    /// Bir stogun farkli birim/odeme planlarina gore birden fazla fiyat satiri olabilir.
    /// </summary>
    [Table("StokFiyat")]
    public class StokFiyat {
        [Key]
        public Guid? StokGuid { get; set; }

        [StringLength(50)]
        public string StokKodu { get; set; } = string.Empty;

        [StringLength(50)]
        public string CariKodu { get; set; } = string.Empty;

        public double Fiyat { get; set; }

        public short BirimPntr { get; set; }

        [StringLength(20)]
        public string Birim { get; set; } = string.Empty;

        [StringLength(50)]
        public string IskKodu { get; set; } = string.Empty;

        [StringLength(50)]
        public string OdemeKodu { get; set; } = string.Empty;
    }
}
