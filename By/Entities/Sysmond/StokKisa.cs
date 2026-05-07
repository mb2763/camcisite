using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace By.Entities.Sysmond {
     public  class StokKisa {

        public int STOCKID { get; set; }
        public string STOCKNO { get; set; }
        public string STOCKNAME { get; set; } 

        public static string GetSelectSql(string andwhere ,int topAdet=0) {
            string topSql = "";
            if (topAdet>0) {
                topSql = " top " + topAdet;
                }
            string sql = $@"select {topSql}   STOCKID,STOCKNO,STOCKNAME  from STOCK  where 1=1 " + andwhere;
            return sql;
            }


        }
    }
