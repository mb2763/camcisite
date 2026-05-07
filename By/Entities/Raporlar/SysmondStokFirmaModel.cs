namespace By.Entities.Raporlar {
    public class SysmondStokFirmaModel {
        public int FirmaId{ get; set; }
        public string FirmaAdi { get; set; }
        public string FirmaKodu { get; set; }


        public static string GetSelectSql() {
            var sql = $@"SELECT ITEMNO as FirmaId,CODE as FirmaKodu,DESCRIPTION as FirmaAdi FROM GLBSPECDEF 
                         WHERE ROOT = 'VE_STOCK'
                         AND ROOTFIELD = 'SPECCODE1'
                         AND COMPANYID = 18 ";
            return sql;
            }

        }
    }