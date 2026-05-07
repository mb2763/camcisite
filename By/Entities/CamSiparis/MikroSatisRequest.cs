namespace By.Entities.CamSiparis {
    // Mikro API SatisFaturasi/SatisFat endpoint için DTO
    public class MikroSatisRequest {
        public int IslemTipi { get; set; } = 1;        // Satis = 1
        public string Seri { get; set; } = string.Empty;
        public int? Sira { get; set; }
        public DateTime Tarih { get; set; }
        public string CariKod { get; set; } = string.Empty;
        public string BelgeNo { get; set; } = string.Empty;
        public DateTime? BelgeTarih { get; set; }
        public string Aciklama { get; set; } = string.Empty;
        public string PlasiyerKodu { get; set; } = string.Empty;
        public int Vade { get; set; } = 30;
        public bool KdvDahilMi { get; set; } = false;
        public byte Cinsi { get; set; } = 7;            // 7 = Perakende
        public byte CariCins { get; set; } = 0;
        public byte TicaretTuru { get; set; } = 0;
        public byte GrupNo { get; set; } = 0;
        public byte Tpoz { get; set; } = 0;
        public byte FaturaBelgeTuru { get; set; } = 0;
        public byte? DovizCinsi { get; set; } = 0;
        public MikroSatisEvrakAciklama? EvrakAciklama { get; set; }
        public List<MikroSatisKalem> Kalemler { get; set; } = new();
    }

    public class MikroSatisKalem {
        public string StokKod { get; set; } = string.Empty;
        public string Barkod { get; set; } = string.Empty;
        public double Miktar { get; set; }              // m² (ToplamAlan)
        public double Tutar { get; set; }               // Satır tutarı (KDV hariç)
        public byte BirimPntr { get; set; } = 1;
        public byte VergiPntr { get; set; } = 1;
        public double KdvOrani { get; set; } = 20;
        public double Iskonto1 { get; set; } = 0;
        public int DepoNo { get; set; } = 1;
        public string Aciklama { get; set; } = string.Empty;
        public byte KalemTipi { get; set; } = 0;       // 0 = Stok
    }

    public class MikroSatisEvrakAciklama {
        public string Aciklama1 { get; set; } = string.Empty;
        public string Aciklama2 { get; set; } = string.Empty;
    }
}
