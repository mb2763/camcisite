namespace By.Entities.CamSiparis {
    /// <summary>
    /// YazdirmaDizayni.DizaynJson icine serialize edilen ayar agaci.
    /// </summary>
    public class YazdirmaDizayniModel {
        public DizaynSirket Sirket { get; set; } = new();
        public DizaynSayfa Sayfa { get; set; } = new();
        public DizaynBilgi Bilgi { get; set; } = new();
        public List<DizaynSutun> Sutunlar { get; set; } = new();
        public DizaynToplam Toplamlar { get; set; } = new();
        public DizaynImza Imza { get; set; } = new();
        public DizaynFooter Footer { get; set; } = new();

        public static YazdirmaDizayniModel Varsayilan(string dizaynTipi) {
            var fiyatli = !string.Equals(dizaynTipi, "Ucretsiz", StringComparison.OrdinalIgnoreCase);
            return new YazdirmaDizayniModel {
                Sirket = new DizaynSirket {
                    Baslik = "TMG CAM YAPI METAL SAN. TIC. LTD. STI",
                    AltBaslik = "",
                    FisBaslik = fiyatli ? "CAM SIPARIS FISI" : "CAM TESLIM FISI",
                    LogoUrl = "/images/TMG-logo.png",
                    LogoGoster = true
                },
                Sayfa = new DizaynSayfa { Yon = "Portrait", KenarBoslukMm = 10, FontPt = 9 },
                Bilgi = new DizaynBilgi(),
                Sutunlar = VarsayilanSutunlar(fiyatli),
                Toplamlar = new DizaynToplam { Goster = fiyatli },
                Imza = new DizaynImza { Sol = "Hazirlayan", Sag = fiyatli ? "Onaylayan" : "Teslim Alan" },
                Footer = new DizaynFooter()
            };
        }

        public static List<DizaynSutun> VarsayilanSutunlar(bool fiyatli) {
            var liste = new List<DizaynSutun> {
                new() { Alan = "StokKodu",   Baslik = "StokNo",  Sira = 1,  Gorunur = true, GenislikMm = 18, Hizalama = "left" },
                new() { Alan = "StokAdi",    Baslik = "StokAdi", Sira = 2,  Gorunur = true, GenislikMm = 42, Hizalama = "left" },
                new() { Alan = "Boy",        Baslik = "Boy",     Sira = 3,  Gorunur = true, GenislikMm = 10, Hizalama = "right" },
                new() { Alan = "En",         Baslik = "En",      Sira = 4,  Gorunur = true, GenislikMm = 10, Hizalama = "right" },
                new() { Alan = "Adet",       Baslik = "Adet",    Sira = 5,  Gorunur = true, GenislikMm = 10, Hizalama = "center" },
                new() { Alan = "Pozisyon",   Baslik = "Poz",     Sira = 6,  Gorunur = true, GenislikMm = 9,  Hizalama = "center" },
                new() { Alan = "BirimAlan",  Baslik = "BrAlan",  Sira = 7,  Gorunur = true, GenislikMm = 13, Hizalama = "right" },
                new() { Alan = "ToplamAlan", Baslik = "T.Alan",  Sira = 8,  Gorunur = true, GenislikMm = 13, Hizalama = "right" },
                new() { Alan = "Menfez",     Baslik = "M",       Sira = 9,  Gorunur = true, GenislikMm = 7,  Hizalama = "center" },
                new() { Alan = "Delik",      Baslik = "D",       Sira = 10, Gorunur = true, GenislikMm = 7,  Hizalama = "center" },
                new() { Alan = "Sablon",     Baslik = "S",       Sira = 11, Gorunur = true, GenislikMm = 7,  Hizalama = "center" },
                new() { Alan = "Kesim",      Baslik = "K",       Sira = 12, Gorunur = true, GenislikMm = 7,  Hizalama = "center" },
                new() { Alan = "Bondin",     Baslik = "B",       Sira = 13, Gorunur = true, GenislikMm = 7,  Hizalama = "center" },
                new() { Alan = "Karolaj",    Baslik = "Krj",     Sira = 14, Gorunur = true, GenislikMm = 8,  Hizalama = "center" },
                new() { Alan = "Argon",      Baslik = "Ar",      Sira = 15, Gorunur = true, GenislikMm = 7,  Hizalama = "center" },
                new() { Alan = "DusukO",     Baslik = "DO",      Sira = 16, Gorunur = true, GenislikMm = 7,  Hizalama = "center" },
                new() { Alan = "Rodaj",      Baslik = "Ro",      Sira = 17, Gorunur = true, GenislikMm = 7,  Hizalama = "center" },
                new() { Alan = "Kanal",      Baslik = "Ka",      Sira = 18, Gorunur = true, GenislikMm = 7,  Hizalama = "center" },
                new() { Alan = "Bizote",     Baslik = "Bz",      Sira = 19, Gorunur = true, GenislikMm = 7,  Hizalama = "center" },
                new() { Alan = "NotVar",     Baslik = "No",      Sira = 20, Gorunur = true, GenislikMm = 7,  Hizalama = "center" },
                new() { Alan = "Fiyat",      Baslik = "Fiyat",   Sira = 21, Gorunur = fiyatli, GenislikMm = 14, Hizalama = "right" },
                new() { Alan = "NetTutar",   Baslik = "Tutar",   Sira = 22, Gorunur = fiyatli, GenislikMm = 14, Hizalama = "right" },
            };
            return liste;
        }
    }

    public class DizaynSirket {
        public string Baslik { get; set; } = string.Empty;
        public string AltBaslik { get; set; } = string.Empty;
        public string FisBaslik { get; set; } = string.Empty;
        public string LogoUrl { get; set; } = string.Empty;
        public bool LogoGoster { get; set; } = true;
        public string BaslikRengi { get; set; } = "#1565c0";
    }

    public class DizaynSayfa {
        public string Yon { get; set; } = "Portrait";   // Portrait | Landscape
        public int KenarBoslukMm { get; set; } = 10;
        public int FontPt { get; set; } = 9;
    }

    public class DizaynBilgi {
        public bool SipNoGoster { get; set; } = true;
        public bool TarihGoster { get; set; } = true;
        public bool TeslimTarihGoster { get; set; } = true;
        public bool CariUnvanGoster { get; set; } = true;
        public bool MusteriAdiGoster { get; set; } = true;
        public bool BelgeNoGoster { get; set; }
        public bool AciklamaGoster { get; set; } = true;
    }

    public class DizaynSutun {
        public string Alan { get; set; } = string.Empty;     // SatisSiparisHareket property adi
        public string Baslik { get; set; } = string.Empty;   // Yazdirma basligi
        public int Sira { get; set; }
        public bool Gorunur { get; set; } = true;
        public int GenislikMm { get; set; } = 10;
        public string Hizalama { get; set; } = "left";       // left | center | right
    }

    public class DizaynToplam {
        public bool Goster { get; set; } = true;
        public bool AraToplamGoster { get; set; } = true;
        public bool KdvGoster { get; set; } = true;
        public bool GenelToplamGoster { get; set; } = true;
    }

    public class DizaynImza {
        public bool Goster { get; set; } = true;
        public string Sol { get; set; } = "Hazirlayan";
        public string Sag { get; set; } = "Onaylayan";
    }

    public class DizaynFooter {
        public bool Goster { get; set; } = true;
        public string Not { get; set; } = string.Empty;
    }
}
