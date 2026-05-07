namespace By.Entities.Raporlar {
    public class SysmondStokOzelKodModel {
        public int OzelKodId{ get; set; }
        public string OzelKod { get; set; }
        public string OzelKodAdi { get; set; }

        public static string GetSelectOzelKod2Sql() {
            var sql = $@" SELECT ITEMNO as OzelKodId,CODE as OzelKod,DESCRIPTION as OzelKodAdi FROM GLBSPECDEF 
                         WHERE ROOT = 'VE_STOCK'
                         AND ROOTFIELD = 'SPECCODE2'
                         AND COMPANYID =18";
            return sql;
            }

        public static string GetSelectOzelKod3Sql() {
            var sql = $@" SELECT ITEMNO as OzelKodId,CODE as OzelKod,DESCRIPTION as OzelKodAdi FROM GLBSPECDEF 
                         WHERE ROOT = 'VE_STOCK'
                         AND ROOTFIELD = 'SPECCODE3'
                         AND COMPANYID = 18 ";
            return sql;
            }

        public static string GetSelectOzelKod9Sql() {
            var sql = $@"SELECT ITEMNO as OzelKodId,CODE as OzelKod,DESCRIPTION as OzelKodAdi FROM GLBSPECDEF 
                         WHERE ROOT = 'VE_STOCK'
                         AND ROOTFIELD = 'SPECCODE9'
                         AND COMPANYID =18 ";
            return sql;
            }

        public static string GetSelectOzelKod10Sql() {
            var sql = $@" SELECT ITEMNO as OzelKodId,CODE as OzelKod,DESCRIPTION as OzelKodAdi FROM GLBSPECDEF 
                         WHERE ROOT = 'VE_STOCK'
                         AND ROOTFIELD = 'SPECCODE10'
                         AND COMPANYID =10 ";
            return sql;
            }


        }
    }