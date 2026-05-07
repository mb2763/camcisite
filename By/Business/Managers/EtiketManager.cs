using By.Business.Etiketler;
using By.Entities.Etiketler;
using By.QueryBuilder.Data;
using By.QueryBuilder.Models;
using By.QueryBuilder.Result;
using System.Security.Cryptography;

namespace By.Business.Managers {
    public class EtiketManager {
     public   IEtiketService SrvEtiket {  get; set; }
        public IEtiketHareketService SrvEtiketHr { get; set; }
        public EtiketManager(IEtiketService srvEtiket, IEtiketHareketService srvEtiketHr) {
            SrvEtiket = srvEtiket;
            SrvEtiketHr = srvEtiketHr;
            }

        public async Task<IDataResult<bool>> SaveEtiket(Etiket mdl, List<EtiketHareket> Hareketler) {
            if (mdl.Id == null || mdl.Id == Guid.Empty)
                mdl.Id = ByGuid.NewGuid();

            foreach (var itm in Hareketler) {
                if (itm.Id == null || itm.Id == Guid.Empty) {
                    itm.Id = ByGuid.NewGuid();
                    }
                itm.EtkId = mdl.Id;
                }
            List<ExecuteTransactionModel> lis = new List<ExecuteTransactionModel>();
            lis.Add(new ExecuteTransactionModel(SrvEtiket.GetInsertOrUpdateSqlWithId(""), mdl));
            lis.Add(new ExecuteTransactionModel(SrvEtiketHr.GetDeleteSql($" where EtkId='{mdl.Id}'  "), null));// eskileri temizle
            lis.Add(new ExecuteTransactionModel(SrvEtiketHr.GetInsertOrUpdateSqlWithId(""), Hareketler));
            var rs = await SrvEtiket.ExecuteTransactionAync(lis);
            return rs;
            }

        public    IDataResult<bool>  UpdateSeriSira(Etiket model, string donseri, string donsira) {
            List<ExecuteTransactionModel> lis = new List<ExecuteTransactionModel>();
            lis.Add(new ExecuteTransactionModel( $" Update Etiket Set Seri='{donseri}',Sira='{donsira}' ,Aktarildi = 1 where Id = '{model.Id}' ",null));
            
            var rs =   SrvEtiket.ExecuteTransaction(lis);
            return rs;
            }


        }
    }
