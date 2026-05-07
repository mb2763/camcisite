using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace By.Entities.Sysmond {
     public  class CariFaturaModel {

        public int CariId { get; set; }
        public string CariKodu { get; set; }
        public string CariUnvan { get; set; }
        public string VergiNo { get; set; }
        public double ToplamAlisTutari { get; set; }
        public double ToplamIadeTutari { get; set; }
        public double DevirToplami { get; set; }
        public double EfaturaToplami { get; set; } = 0;
        public double Fark { get; set; }
        public static string GetSelectSql() {
           
            string sql = $@"SELECT 
    a.ACTID AS CariId,
    a.ACTNO AS CariKodu,
    a.ACTNAME AS CariUnvan,
	a.TAXNO as VergiNo,
    ISNULL(al.ToplamAlisTutari, 0) AS ToplamAlisTutari,
    ISNULL(ia.ToplamIadeTutari, 0) AS ToplamIadeTutari,
    ISNULL(a.CREDITLIMIT, 0) AS DevirToplami
FROM ACT a
LEFT JOIN (
    SELECT ACTID, SUM(TOTAL) AS ToplamAlisTutari
    FROM VE_INVOICE
    WHERE COMPANYID = 18 AND TRANSTYPE = 201 and TRANSDATE>='2024-01-01'
    GROUP BY ACTID
) al ON a.ACTID = al.ACTID
LEFT JOIN (
    SELECT ACTID, SUM(TOTAL) AS ToplamIadeTutari
    FROM VE_INVOICE
    WHERE COMPANYID = 18 AND TRANSTYPE = 204 and TRANSDATE>='2024-01-01'
    GROUP BY ACTID
) ia ON a.ACTID = ia.ACTID
WHERE a.COMPANYID = 18  and a.GROUPCODE ='TEDARİKÇİ'
ORDER BY a.ACTNAME";
            return sql;
            }


        }
    }
