namespace By.Entities.Sysmond {
    public class EtiketEvrakModel {
        public bool Aktarildi { get; set; }
        public string EvrakSeri { get; set; }
        public int EvrakSira { get; set; }
        public Nullable<int> Etkb_evrakno_sira { get; set; }
        public string Etkb_aciklama { get; set; }
        public string Etkb_belge_no { get; set; }
        public Nullable<System.DateTime> Etkb_belge_tarih { get; set; }
        public string Etkb_EtiketTip { get; set; }
        public Nullable<byte> Etkb_BasimTipi { get; set; }
        public Nullable<short> Etkb_BasimAdet { get; set; }
        public string? Etkb_DepoNo { get; set; }
        public string Etkb_StokKodu { get; set; }
        public int? Etkb_RenkNo { get; set; }
        public Nullable<int> Etkb_BedenNo { get; set; }
        public string Etkb_Barkodu { get; set; }
        public string Etkb_special3 { get; set; }
        public string Etkb_special2 { get; set; }
        public string Kullanici { get; set; }
        public DateTime Etkb_create_date { get; set; }
        public Nullable<double> Etkb_BasilacakMiktar { get; set; }
        public EtiketEvrakModel() {
            Etkb_aciklama = "";
            Etkb_belge_no = "";
            Etkb_StokKodu = "";
            Etkb_Barkodu = "";
            Etkb_special3 = "";
            Etkb_special2 = "";
            Kullanici = "";
            Etkb_create_date = DateTime.Now;
            }
        }
    }