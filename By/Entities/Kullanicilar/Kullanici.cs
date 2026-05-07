
using By.QueryBuilder.Attributes;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace By.Entities.Kullanicilar;
public class Kullanici {
    [Key] public Guid? Id { get; set; } 
    [StringLength(50)] public string Subesi { get; set; } 
    [StringLength(50)] public string KullaniciAdi { get; set; }
    [StringLength(150)] public string Sifre { get; set; }
    [StringLength(50)] public string Adi { get; set; }
    [StringLength(50)] public string Soyadi { get; set; }  
    [StringLength(50)] public string Cep { get; set; }  
    [StringLength(50)] public string Rolu { get; set; }
    [StringLength(50)] public string Gorevi { get; set; }
    public bool Admin { get; set; }
    [DefaultValue(1)] public bool Aktif { get; set; }
     

    public Kullanici() {
        Id = Guid.Empty;
        KullaniciAdi = "";
        Adi = "";
        Soyadi = "";
        Sifre = ""; 
        Admin = false;
        Aktif = true; 
        Rolu = "";
        Cep = ""; 
        Subesi = "";
        Gorevi = ""; 
    }
    public Kullanici(bool temizle) {
        Id = Guid.Empty;
        KullaniciAdi = "";
        Adi = "";
        Soyadi = "";
        Sifre = "";
        
        Admin = false;
        Aktif = true; 
        Rolu = "";
        Cep = ""; 
        Subesi = "";
        Gorevi = ""; 
    }
     
    [Ignore]
    public string Tuz {
        get {
            return "hizmetconnect";
        }
    }
    public static string GetTuz() {
        return "hizmetconnect";
    }
    public static string Sifrele64(string yazi1, string yazihash) {
        try {
            string yazi = yazi1 + yazihash;
            var MD5şifreleyici = System.Security.Cryptography.MD5.Create();
            byte[] baytlar = System.Text.ASCIIEncoding.Default.GetBytes(yazi);
            byte[] hash = MD5şifreleyici.ComputeHash(baytlar);
            double kapasite = (hash.Length * 2 + (hash.Length / (double)8));
            System.Text.StringBuilder sb = new System.Text.StringBuilder((int)kapasite);
            int I;
            var loopTo = hash.Length - 1;
            for (I = 0; I <= loopTo; I++)
                sb.Append(BitConverter.ToString(hash, I, 1));
            return sb.ToString().TrimEnd(new char[] { ' ' });
        } catch //(Exception ex)
          {
            return "";
        }
    }
}
