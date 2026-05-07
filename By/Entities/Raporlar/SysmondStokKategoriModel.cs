namespace By.Entities.Raporlar {
    public class SysmondStokKategoriModel {
        public int KatId{ get; set; }
        public string KatAdi { get; set; }
        public string KatKodu { get; set; }

        public static string GetSelectSql() {
            var sql = $@" SELECT ITEMNO as KatId,CODE as KatKodu,DESCRIPTION as KatAdi FROM GLBSPECDEF 
             WHERE ROOT = 'VE_STOCK'
             AND ROOTFIELD = 'GROUPCODE'
             AND COMPANYID = 18";
            return sql;
            }
        }
    }