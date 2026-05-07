
using By.Business.Faturalar;
using By.DataAccess;

using By.Entities.Fatura;
using By.QueryBuilder.Data;
using By.QueryBuilder.Models;
using By.QueryBuilder.Result;

using System.Data;
using System.Security.Cryptography;

namespace By.Business.Managers {
    public class FaturaManager {
        IFaturaService SrvFatura;
        IFaturaHareketService SrvFaturaHr;
        IFaturaRaporService SrvFaturaRapor;
        private readonly IMikroSqlConnectionFactory _mikroSqlConnectionFactory;
        public FaturaManager(IFaturaService srvFat, IFaturaHareketService srvFatHr, IFaturaRaporService srvFaturaRapor, IMikroSqlConnectionFactory mikroSqlConnectionFactory) {
            SrvFatura = srvFat;
            SrvFaturaHr = srvFatHr;
            SrvFaturaRapor = srvFaturaRapor;
            _mikroSqlConnectionFactory= mikroSqlConnectionFactory;
            }

        public async Task<IDataResult<bool>> SaveFatura(Fatura mdl, List<FaturaHareket> Hareketler) {
            if (mdl.Id == null || mdl.Id == Guid.Empty)
                mdl.Id = ByGuid.NewGuid();
            
            foreach (var itm in Hareketler) {
                if (itm.Id == null || itm.Id == Guid.Empty) {
                    itm.Id = ByGuid.NewGuid();
                    }
                itm.FatId = mdl.Id;
                itm.FisId = mdl.FisId;
                }
            List<ExecuteTransactionModel> lis = new List<ExecuteTransactionModel>();
            lis.Add(new ExecuteTransactionModel(SrvFatura.GetInsertOrUpdateSqlWithId(""), mdl));
            lis.Add(new ExecuteTransactionModel(SrvFaturaHr.GetDeleteSql($" where FatId='{mdl.Id}'  "), null));// eskileri temizle
            lis.Add(new ExecuteTransactionModel(SrvFaturaHr.GetInsertOrUpdateSqlWithId(""), Hareketler));
            var rs = await SrvFatura.ExecuteTransactionAync(lis);
            return rs;
            }

        public async Task<IDataResult<bool>> SaveFaturaRapor(FaturaRapor mdl) {
            if (mdl.Id == null || mdl.Id == Guid.Empty)
                mdl.Id = ByGuid.NewGuid();

            List<ExecuteTransactionModel> lis = new List<ExecuteTransactionModel>();
            lis.Add(new ExecuteTransactionModel(SrvFaturaRapor.GetInsertOrUpdateSqlWithId(""), mdl));
            var rs = await SrvFaturaRapor.ExecuteTransactionAync(lis);
            return rs;
            }

        public async Task<List<FaturaRapor>> GetKontrolRaporlari() {
            var rs = await SrvFaturaRapor.GetRaporListByWhere(" WHERE RaporDurumu = 'Tamamlandi' ");
            if (rs.Success && rs.Data != null)
                return rs.Data.ToList();
            return new List<FaturaRapor>();
            }

        public async Task<FaturaRapor?> GetKontrolRaporuByHareketGuid(Guid stokHareketGuid) {
            var rs = await SrvFaturaRapor.GetRaporListByWhere($" WHERE StokHareketGuid = '{stokHareketGuid}' ");
            if (rs.Success && rs.Data != null)
                return rs.Data.FirstOrDefault();
            return null;
            }

        public async Task<List<FaturaRapor>> GetTumKontrolRaporlari() {
            var rs = await SrvFaturaRapor.GetRaporListByWhere("");
            if (rs.Success && rs.Data != null)
                return rs.Data.ToList();
            return new List<FaturaRapor>();
            }

        public IDataResult<bool> UpdateSeriSira(Fatura model, string donseri, string donsira) {
            List<ExecuteTransactionModel> lis = new List<ExecuteTransactionModel>();
            lis.Add(new ExecuteTransactionModel( $" Update Fatura SET Seri='{donseri}',Sira='{donsira}' where Id = '{model.Id}' ",null));
            
            var rs =   SrvFatura.ExecuteTransaction(lis);
            return rs;
            }

       
        }
    }
