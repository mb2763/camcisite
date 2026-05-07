using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace By.Entities.Sysmond {
    public class SysmondStokUpdateModel {

        public int StokID { get; set; }
        public string StokKodu { get; set; }
        public string StokAdi { get; set; }
        public string StokAdi2 { get; set; }
        public string StokTip { get; set; } // 900 -MAMül 901 Yarı mamul
        public string GrupKodu { get; set; }
        public string CariKodu { get; set; }
        public int BirimId { get; set; }
        public string OzelKod { get; set; }
        public string Doviz { get; set; }
        public double Kdv { get; set; }
        public string Firma { get; set; } //SPECCODE1
        public string Aciklama { get; set; }
        public int KategoriId { get; set; }
        public double AlisFiyat { get; set; }
        public double SatisFiyat { get; set; }
        //public List<SysmondBarkodModel> BarkodList { get; set; }



        }
    }
