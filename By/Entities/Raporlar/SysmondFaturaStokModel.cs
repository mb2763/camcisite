using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace By.Entities.Raporlar {
    public class SysmondFaturaStokModel {
        public string KOD { get; set; }
        public string CARIKOD { get; set; }
        public string FISNO { get; set; }
        public int EVRAKSIRA { get; set; }
        public string CARIUNVAN { get; set; }
        public string STOK_ADI { get; set; }
        public string CARI_SEHRI { get; set; }
        public string ANA_GRUP_ADI { get; set; }
        public string SUBE { get; set; }
        //public double MERKEZ_DEPO { get; set; }
        //public double ALTIPARMAK { get; set; }

        public double? YILDIRIM { get; set; }
        public double? BALKAN { get; set; }
        public double? DEPO { get; set; }
        public double? KENT_MEYDANI { get; set; }
        public double? FOMARA { get; set; }
        public double? FSM_BULVARI { get; set; }
        public double? GURSU { get; set; }
        public double? DEMIRTAS { get; set; }


        public double? MIKTAR { get; set; }
        public double? TOPLAMMIKTAR { get; set; }
        public double? SONALISFIYAT { get; set; }
        public double? TUTAR { get; set; }
        public double? FIYAT { get; set; }
        public double? KAR { get; set; }
        public DateTime?  TARIH { get; set; }

        public static string fatListSql = @"select RECEIPTID as FisId,RECEIPTNO as FisNo,TRANSDATE as Tarih,ACTID as CariId,ACTNAME as Cari,DEPOTID as DepoId,DEPOTNAME as DepoNo,
                                        DESCRIPTION as Aciklama,CURRCODE as Doviz,
                                        PRODUCTSUM as ToplamAraTutar, TOTAL as NetTutar,VATSUM as ToplamKdv,INSERTUSERID as KayitEden,EDITUSERID as Guncelleyen,INSERTDATE as KayitTarihi,
                                        EDITDATE as GuncellemeTarihi,SPECCODE2  as OzelKod2,TAXNO as VergiNo
                                        from VE_INVOICE i WHERE COMPANYID=18 and TRANSTYPE=201 AND TRANSDATE >= DATEADD(MONTH, -1, CAST(GETDATE() AS DATE)) ";

        }
    }