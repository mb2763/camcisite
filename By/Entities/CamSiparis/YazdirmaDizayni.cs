using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace By.Entities.CamSiparis {
    [Table("YazdirmaDizayni")]
    public class YazdirmaDizayni {
        [Key]
        public Guid Id { get; set; }

        public string Adi { get; set; } = string.Empty;
        public string Aciklama { get; set; } = string.Empty;

        // "Siparis" (fiyatli) | "Ucretsiz" (fiyatsiz/teslim) — ayrim icin tip
        public string DizaynTipi { get; set; } = "Siparis";

        // Tum dizayn ayarlari JSON: sirket basligi, logo, sutun secim/sira/baslik,
        // sayfa yon/kenar bosluklari, bilgi alanlari, toplam-imza-footer secenekleri.
        // Logo base64 olarak saklandiginda MB seviyesine cikabilir; tablo olusturulduktan sonra
        // DatabaseOlustur ve SaveDizayn'daki migration bu kolonu NVARCHAR(MAX) olarak genisletir.
        public string DizaynJson { get; set; } = string.Empty;

        public bool VarsayilanMi { get; set; }
        public bool Aktif { get; set; } = true;

        public string KayitEden { get; set; } = string.Empty;
        public DateTime KayitTarihi { get; set; } = DateTime.Now;
        public string Guncelleyen { get; set; } = string.Empty;
        public DateTime? GuncellemeTarihi { get; set; }
    }
}
