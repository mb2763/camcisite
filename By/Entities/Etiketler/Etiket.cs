using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace By.Entities.Etiketler {

    [Table("Etiket")]
    public class Etiket {
        [Key] public Guid? Id { get; set; }
        [StringLength(50)] public string Subesi { get; set; } 
        public DateTime? Tarih { get; set; }
        [StringLength(50)] public string Seri { get; set; }
        [StringLength(50)] public string Sira { get; set; }
        [StringLength(50)] public string DepoNo { get; set; }
        [StringLength(50)] public string EtiketTip { get; set; }
        [StringLength(500)] public string Aciklama { get; set; }
        [StringLength(500)] public string Doviz { get; set; }
        public double ToplamAraTutar { get; set; }
        public double ToplamKdv { get; set; } 
        public double NetTutar { get; set; }
        public int KalemSayisi { get; set; }

        public bool Aktarildi { get; set; }


        //[DefaultValue(1)] public bool Aktif { get; set; }

        //[StringLength(50)] public string Kodu { get; set; }


        }
    }
