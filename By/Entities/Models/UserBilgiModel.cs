using System.ComponentModel.DataAnnotations;

namespace By.Entities.Models {

    public class UserBilgiModel {
        [Key]
        public string UserName { get; set; }
        public string AdiSoyadi { get; set; }
    
        public string RoluString { get; set; }
        public string? FirmaId { get; set; }
        public string BasicToken { get; set; }
        public string? FirmaAdi { get; set; }
        public short? GirisYapildi { get; set; }
        public short? MobilKullanici { get; set; }
       
        public DateTime? SonGiris { get; set; }
        public UserBilgiModel() {
            UserName = "";
            AdiSoyadi = "";
            
            RoluString = "";
            GirisYapildi = 0;
            MobilKullanici = 0; 
            FirmaId = "";
            FirmaAdi = "";
            BasicToken = "";
        }
    }
}
