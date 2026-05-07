using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace By.Entities.Plasiyer {
    /// <summary>
    /// Cari hesap bakiye bilgisi. PlasiyerWebConnect Mikro'dan ceker, FaturaRaporDB'ye yazar.
    /// PlasiyerWebConnect tablo adi: CariHesapBakiye (GetInsertSql: INSERT INTO dbo.CariHesapBakiye)
    /// </summary>
    [Table("CariHesapBakiye")]
    public class CariBakiye {
        [Key]
        public Guid? CariGuid { get; set; }

        [StringLength(50)]
        public string CariKodu { get; set; } = string.Empty;

        public double Bakiye { get; set; }
    }
}
