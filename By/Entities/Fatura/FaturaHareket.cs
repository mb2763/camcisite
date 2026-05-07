using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace By.Entities.Fatura {
    [Table("FaturaHareket")]
    public class FaturaHareket {
        [Key] public Guid? Id { get; set; }
        public Guid? FatId { get; set; }
        public int? FisId { get; set; }
        public int? StokId { get; set; }
        public string? StokKodu { get; set; }
        public string? StokAdi { get; set; }
        public string? Kategori { get; set; }
        public string? Firma { get; set; }
        public double? Kdv { get; set; }
        public double? SatisKdv { get; set; }
        public string? Barkodu { get; set; }
        public string? Birimi { get; set; }       
        public double? Fiyat { get; set; }
        public string? Doviz { get; set; }
        public double Miktar { get; set; }
        public double AraTutar { get; set; }
        public double KdvTutar { get; set; }
        public double NetFiyatKdvsiz { get; set; }
        public double NetFiyatKdvli { get; set; }
        public double SonAlisFiyat { get; set; }
        public double SonSatisFiyat { get; set; }
         public  void TutarAyarla() {
            AraTutar = Miktar * Fiyat.Value;
            KdvTutar = ( AraTutar*  Kdv.Value) / 100;
            NetFiyatKdvsiz =  AraTutar;
            NetFiyatKdvli  =  AraTutar + KdvTutar; 
            }
        public static string fatHarListSql = @"select top 1000 RECEIPTID as FisId,s.STOCKID as StokId,s.STOCKNO as StokKodu,s.STOCKNAME as StokAdi, VAT as Kdv,
	   BARCODE as Barkodu,PRICE as Fiyat,i.CURRCODE as Doviz, QUANTITY as Miktar,i.UNITNAME as Birimi,NETPRICE as AraTutar,VATTOTAL as KdvTutar,s.STOCK_OZELKOD1 as Firma,
		TOTAL as NetFiyatKdvli,NETPRICE as NetFiyatKdvsiz,s.GROUPCODE as Kategori,s.VATSALES as SatisKdv,        CASE
            WHEN LASTPURCPRICE > 0
                THEN s.LASTPURCPRICE
            ELSE
                (SELECT PRICE 
                 FROM STOCKPRICE spp 
                 WHERE s.STOCKID = spp.STOCKID 
                 AND STOCKPRICETYPEID = 27 
                 AND spp.COMPANYID = 18)
        END AS SonAlisFiyat,
		(SELECT PRICE 
                 FROM STOCKPRICE spp 
                 WHERE s.STOCKID = spp.STOCKID 
                 AND STOCKPRICETYPEID = 26
                 AND spp.COMPANYID = 18)
        AS SonSatisFiyat		

from VE_INVOICEITEM i
INNER JOIN VE_STOCK s ON i.STOCKID=s.STOCKID
WHERE i.COMPANYID=18";
        }
    }