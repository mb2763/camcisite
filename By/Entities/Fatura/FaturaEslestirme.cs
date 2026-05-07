using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace By.Entities.FaturaEslestirme {

    [Table("FaturaEslestirme")]
    public class FaturaEslestirme {
       [Key] 
        public string EfaturaNo { get; set; }
        public int FisId { get; set; }
        public bool? Eslesti { get; set; }
        public DateTime? Tarih { get; set; }
        [StringLength(50)] public string FisNo { get; set; }

        public int DepoId { get; set; }
        [StringLength(50)] public string DepoNo { get; set; }
        [StringLength(50)] public string BelgeNo { get; set; }
        [StringLength(50)] public string Cari { get; set; }
        public int CariId { get; set; }

        [StringLength(500)] public string Aciklama { get; set; }
        [StringLength(500)] public string Doviz { get; set; }
        public double ToplamAraTutar { get; set; }
        public double ToplamKdv { get; set; } 
        public double NetTutar { get; set; }
        public int KalemSayisi { get; set; }
        public bool Aktarildi { get; set; }
        [StringLength(50)] public string KayitEden { get; set; }
        [StringLength(50)] public string Guncelleyen { get; set; }
        public DateTime? KayitTarihi { get; set; }
        public DateTime? GuncellemeTarihi { get; set; }
        public string OzelKod2 { get; set; }
        public string EfaturaMusteriNo { get; set; }
        public string EfaturaSube { get; set; }

        public string EfaturaCari { get; set; }
        public DateTime? EfaturaTarihi { get; set; }
        public double? EfaturaTutari { get; set; }
        public string EfaturaStatu { get; set; }


      
        }
    }
