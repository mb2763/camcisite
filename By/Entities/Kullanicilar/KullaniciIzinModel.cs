using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace By.Entities.Kullanicilar;
public class KullaniciIzinModel {
    public Guid? Id { get; set; }
    public bool Durum { get; set; }
    public string Modul { get; set; }
    public string Kodu { get; set; }
    public string Aciklama { get; set; } 
    public Guid? YetId { get; set; }
    public Guid? KulId { get; set; }

}
