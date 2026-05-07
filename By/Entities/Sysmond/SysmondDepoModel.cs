using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace By.Entities.Sysmond {
    public class SysmondDepoModel {
        public int DEPO_ID { get; set; }
        public string DEPO_KOD { get; set; }
        public string DEPO_ADI { get; set; }


        public static string GetSelectSql( string andwhere= "  and COMPANYID=18") {
            var sql = $@" SELECT
DEPOTID as DEPO_ID,
     [DEPOTNO] as DEPO_KOD
      ,[DEPOTNAME] as DEPO_ADI 
      
  FROM [dbo].[DEPOT] WHERE 1=1 " + andwhere ;
            return sql;
            }

        }
    }
