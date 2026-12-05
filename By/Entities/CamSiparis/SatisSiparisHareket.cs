using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace By.Entities.CamSiparis {
    [Table("SatisSiparisHareket")]
    public class SatisSiparisHareket {
        [Key]
        public Guid Id { get; set; }

        public Guid SipId { get; set; }
        public int SatirNo { get; set; }

        public string StokKodu { get; set; } = string.Empty;
        public string StokAdi { get; set; } = string.Empty;

        public double En { get; set; }      // Genişlik (mm)
        public double Boy { get; set; }     // Yükseklik (mm) — büyükten küçüğe sıralanır

        public int Adet { get; set; } = 1;
        public int Pozisyon { get; set; } = 1;

        public double BirimAlan { get; set; }    // En * Boy / 1_000_000 (m²)
        public double ToplamAlan { get; set; }   // BirimAlan * Adet

        public double Kdv { get; set; } = 20;    // KDV %
        public double Fiyat { get; set; }        // m² başına fiyat
        public double EkUcret { get; set; }      // Satır başına sabit ek ücret (cam üretimine eklenir)
        public double Tutar { get; set; }        // (ToplamAlan * Fiyat) + EkUcret
        public double KdvTutar { get; set; }
        public double NetTutar { get; set; }     // Tutar + KdvTutar

        // Boolean seçenekler
        public bool Menfez { get; set; }
        public bool Kesim { get; set; }
        public bool DusukO { get; set; }
        public bool Sablon { get; set; }
        public bool Argon { get; set; }
        public bool Delik { get; set; }
        public bool StdDisi { get; set; }
        public bool Karolaj { get; set; }
        public bool Rodaj { get; set; }
        public bool Kanal { get; set; }
        public bool Bondin { get; set; }
        public bool Bizote { get; set; }
        public bool NotVar { get; set; }

        public string Aciklama { get; set; } = string.Empty;

        public void HesapYap() {
            // Yuvarlamayi araya koymadan hesapla (kucuk olculer icin yuvarlama hatasi birikmesin).
            // BirimAlan / ToplamAlan double olarak tam saklanir; gosterimde .ToString("N3") ile 3 hane.
            // EkUcret satır başına sabit (alan/m² ile carpilmaz, satir tutarina eklenir, KDV'ye dahil olur).
            BirimAlan = En * Boy / 1_000_000.0;
            ToplamAlan = BirimAlan * Adet;
            Tutar = Math.Round((ToplamAlan * Fiyat) + EkUcret, 2);
            KdvTutar = Math.Round(Tutar * Kdv / 100.0, 2);
            NetTutar = Math.Round(Tutar + KdvTutar, 2);
        }

        public SatisSiparisHareket KopyalaYeniSatir() {
            var yeni = (SatisSiparisHareket)MemberwiseClone();
            yeni.Id = Guid.Empty;
            yeni.SatirNo = 0;
            yeni.En = 0;
            yeni.Boy = 0;
            yeni.Adet = 1;
            yeni.BirimAlan = 0;
            yeni.ToplamAlan = 0;
            yeni.Tutar = 0;
            yeni.KdvTutar = 0;
            yeni.NetTutar = 0;
            yeni.EkUcret = 0;
            // StokKodu, StokAdi, Fiyat, Kdv ve boolean bayraklar korunur
            return yeni;
        }
    }
}
