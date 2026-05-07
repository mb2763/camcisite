using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace By.Entities.Plasiyer {
    /// <summary>
    /// Stok eldeki miktar bilgisi. PlasiyerWebConnect Mikro fn_EldekiMiktar'dan ceker.
    /// Insert SQL: INSERT INTO dbo.StokMiktar (StokGuid, StokKodu, Miktar)
    /// </summary>
    [Table("StokMiktar")]
    public class StokMiktar {
        [Key]
        public Guid? StokGuid { get; set; }

        [StringLength(50)]
        public string StokKodu { get; set; } = string.Empty;

        public double Miktar { get; set; }
    }
}
