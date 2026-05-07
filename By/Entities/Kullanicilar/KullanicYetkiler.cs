using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace By.Entities.Kullanicilar;
public class KullaniciYetkiler { 
    public bool Ayarlar_KullaniciKartlari { get; set; } 
    public bool Ayarlar_SubeKartlari { get; set; } 
  
    public bool Personel_PersonelKartlari { get; set; }
    

    public void SetAdmin() { 
        Ayarlar_KullaniciKartlari = true;  
        Ayarlar_SubeKartlari = true;
       
        Personel_PersonelKartlari = true;
       
    }

    public static KullaniciYetkiler GetYetkiler(List<KullaniciIzinModel> mdls) {
        KullaniciYetkiler dt = new();

        foreach (var itm in mdls) {
          //  if (itm.Modul == "" && itm.Kodu == "") {  } 
            if (itm.Modul == "Ayarlar" && itm.Kodu == "KullaniciKartlari") dt.Ayarlar_KullaniciKartlari = itm.Durum;  
            if (itm.Modul == "Ayarlar" && itm.Kodu == "SubeKartlari") dt.Ayarlar_SubeKartlari = itm.Durum; 
            if (itm.Modul == "Personel" && itm.Kodu == "PersonelKartlari") dt.Personel_PersonelKartlari = itm.Durum;
           
        }

        return dt;
    }

}
