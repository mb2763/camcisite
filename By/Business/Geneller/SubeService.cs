using By.Entities.Geneller;
using By.QueryBuilder.Data.MS;
using By.QueryBuilder.Logger;
using By.QueryBuilder.Models;
using By.QueryBuilder.Result;

namespace By.Business.Geneller {
    public class SubeService:BaseServiceMS<Sube> , ISubeService {
        public SubeService(ConnectionStringModel model, ILogManager ilogger) : base(model, ilogger) { }
         
        public async Task<IDataResult<List<string>>> GetGrupAdiList(string alan, string where = "") {

            string sql = $@" SELECT  {alan}    FROM  dbo.Sube {where}  Group By {alan}  Order By {alan} ";
            var rs = await QueryAsync<string>(sql, null);
            if (rs.IsError) {
                return new ErrorDataResult<List<string>>(rs.Message);
            }
            if (rs.Data == null) {
                return new SuccessDataResult<List<string>>(new List<string>());
            }
            return new SuccessDataResult<List<string>>(rs.Data.ToList());
        }
        public   async   Task<IResult> SaveSube(Sube mdl, bool update) {
            var kontrol = await KayitEdilmismi(  mdl.Subesi, mdl.Id, update);
            if (!kontrol.Success) return kontrol;
            var rs = await InsertOrUpdateAsync(mdl);
            return rs;
        }

        private async Task<IResult> KayitEdilmismi(  string sube, Guid? id, bool update) {
            string tabloAdi = "dbo.Sube";
            string idAdi = "Id";
            string sql = $@"Select Count(*) From {tabloAdi} where  Subesi='{sube}'   ";
            if (update) {
                sql = $@"Select Count(*) From {tabloAdi} where {idAdi} <>'{id}'   and Subesi='{sube}'   ";
            }
            var rs = await QueryFirstAsync<int>(sql, null);
            if (!rs.Success) {
                return new ErrorResult(rs.Message);
            } else if (rs.Data > 0) {
                return new ErrorResult("Kod Daha Once Kayıt Edilmiş.");
            }
            return new SuccessResult();
        }
    }
}
