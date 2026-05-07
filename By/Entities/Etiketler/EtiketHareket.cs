using System.ComponentModel.DataAnnotations;
namespace By.Entities.Etiketler {
    public class EtiketHareket {
        [Key] public Guid? Id { get; set; }
        public Guid? EtkId { get; set; }
        public int? StokId { get; set; }
        public string? StokKodu { get; set; }
        public string? StokAdi { get; set; }
        public double? Kdv { get; set; }
        public string? Barkodu { get; set; }
        public string? Birimi { get; set; }
        // public string STOK_RESIM { get; set; }
        public double? Fiyat { get; set; }
        public string? Doviz { get; set; }
        public double Miktar { get; set; }
        public double AraTutar { get; set; }
        public double KdvTutar { get; set; }
        public double NetFiyatKdvsiz { get; set; }
        public double NetFiyatKdvli { get; set; }
        }
    }