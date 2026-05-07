using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace By.Entities.Fatura {

    [Table("Fatura")]
    public class Fatura {
        [Key] public Guid? Id { get; set; }
        [StringLength(50)] public string Subesi { get; set; } 
        public DateTime? Tarih { get; set; }
        [StringLength(50)] public string FisNo { get; set; }
        public int FisId { get; set; }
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
        public string VergiNo { get; set; }

        public static string fatListSql = @"select RECEIPTID as FisId,RECEIPTNO as FisNo,TRANSDATE as Tarih,ACTID as CariId,ACTNAME as Cari,DEPOTID as DepoId,DEPOTNAME as DepoNo,
                                        DESCRIPTION as Aciklama,CURRCODE as Doviz,
                                        PRODUCTSUM as ToplamAraTutar, TOTAL as NetTutar,VATSUM as ToplamKdv,INSERTUSERID as KayitEden,EDITUSERID as Guncelleyen,INSERTDATE as KayitTarihi,
                                        EDITDATE as GuncellemeTarihi,SPECCODE2  as OzelKod2,TAXNO as VergiNo
                                        from VE_INVOICE i WHERE COMPANYID=18 and TRANSTYPE=201 AND TRANSDATE >= DATEADD(MONTH, -1, CAST(GETDATE() AS DATE)) ";



      
        }
    }
