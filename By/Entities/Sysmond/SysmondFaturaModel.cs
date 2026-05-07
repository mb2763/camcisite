using System;

namespace By.Entities.Sysmond {
    public class SysmondFaturaModel {
        public string BelgeNo { get; set; }
        public string Barkodu { get; set; }
        public int CariID { get; set; }
        public int DepoID { get; set; }
        public int BankaID { get; set; }
        public int KasaID { get; set; }
        public DateTime Tarih { get; set; }   
        public int StokId { get; set; }
        public string Aciklama { get; set; }
        public string Aciklama2 { get; set; }
        public string VergiDairesi { get; set; }
        public double Miktar { get; set; }
        public decimal StokFiyat { get; set; }
        public decimal SatirAraFiyat { get; set; }
        public decimal SatirIskontoTutar { get; set; }
        public decimal SatirIskontoYuzde { get; set; }
        public decimal GenelIskontoTutar1 { get; set; }         
        public decimal GenelIskontoTutar2 { get; set; }
        public decimal GenelIskontoYuzde1 { get; set; }
        public decimal GenelIskontoYuzde2 { get; set; }
        public decimal SatirKDVTutar { get; set; }
        public decimal SatirKDVYuzde { get; set; }
        public decimal GenelKDVTutar { get; set; }
        public decimal SatirNetTutar { get; set; }
        public decimal GenelAraTutar { get; set; }
        public decimal GenelNetTutar { get; set; }
        public decimal KasaTutar { get; set; }
        public decimal BankaTutar { get; set; }
        public int EvrakId { get; set; }
        public string FisNo { get; set; }

        }
    }