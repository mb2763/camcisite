using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace By.Entities.CamSiparis {
    [Table("SatisSiparis")]
    public class SatisSiparis {
        [Key]
        public Guid Id { get; set; }

        public string SipNo { get; set; } = string.Empty;
        public DateTime Tarih { get; set; } = DateTime.Today;
        public DateTime? TeslimTarihi { get; set; }

        public string CariKodu { get; set; } = string.Empty;
        public string CariUnvan { get; set; } = string.Empty;
        public string MusteriAdi { get; set; } = string.Empty;

        // Mikro sip_belgeno alanina yansitilir (musterinin verdigi belge / referans no).
        public string BelgeNo { get; set; } = string.Empty;

        public string Aciklama { get; set; } = string.Empty;

        // Taslak | Siparis | Faturalandi | Iptal
        public string Durum { get; set; } = "Taslak";

        public double ToplamAlan { get; set; }
        public int ToplamAdet { get; set; }
        public double AraToplam { get; set; }
        public double ToplamKdv { get; set; }
        public double GenelToplam { get; set; }

        // Mikro sipariş bilgileri (kayıt sonrası dolar)
        public string? MikroEvrakSeri { get; set; }
        public int? MikroEvrakSira { get; set; }

        // Mikro fatura bilgileri (faturalama sonrası dolar)
        public string? FaturaEvrakSeri { get; set; }
        public int? FaturaEvrakSira { get; set; }

        public string KayitEden { get; set; } = string.Empty;
        public DateTime KayitTarihi { get; set; } = DateTime.Now;
        public string Guncelleyen { get; set; } = string.Empty;
        public DateTime? GuncellemeTarihi { get; set; }

        // Fatura işlemi takibi
        public string? FaturaEden { get; set; }
        public DateTime? FaturaTarihi { get; set; }

        // Soft delete (fiziksel silme yapilmaz - listede saklanir, filtre ile gosterilir)
        public bool Silindi { get; set; }
        public string? SilenKullanici { get; set; }
        public DateTime? SilmeTarihi { get; set; }
    }
}
