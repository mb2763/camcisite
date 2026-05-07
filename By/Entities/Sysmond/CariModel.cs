using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace By.Entities.Sysmond {
     public  class CariModel {

        public int CARI_ID { get; set; }
        public string CARI_TIP { get; set; }
        public string CARI_KODU { get; set; }
        public string CARI_UNVAN { get; set; }
        public static string GetSelectSql(string andwhere ,int topAdet=0) {
            string topSql = "";
            if (topAdet>0) {
                topSql = " top " + topAdet;
                }
            string sql = $@"select {topSql}   CARI_ID,CARI_TIP,CARI_KODU,CARI_UNVAN  from View_CariList  where 1=1 " + andwhere;
            return sql;
            }


        }
    }
