using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace By.Entities.Kullanicilar;
public class KullaniciUpdateModel {
    public Guid Id { get; set; }
    public string KullaniciAdi { get; set; }
    public string Adi { get; set; }
    public string Soyadi { get; set; }
    public string Sifre { get; set; }
    public bool Yetkili { get; set; }

}