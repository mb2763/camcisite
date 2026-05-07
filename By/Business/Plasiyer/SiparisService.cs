using By.Entities.Plasiyer;
using By.QueryBuilder.Data.MS;
using By.QueryBuilder.Logger;
using By.QueryBuilder.Models;
using By.QueryBuilder.Result;

namespace By.Business.Plasiyer {
    public class SiparisService : BaseServiceMS<Siparis>, ISiparisService {
        public SiparisService(ConnectionStringModel model, ILogManager logger) : base(model, logger) { }

        public async Task<IDataResult<IEnumerable<Siparis>>> GetListByWhere(string whereSql) {
            var sql = $"SELECT * FROM Siparis {whereSql} ORDER BY Tarih DESC, EvrakNo DESC";
            return await QueryAsync<Siparis>(sql, null);
        }

        public async Task<IDataResult<Siparis>> GetById(Guid sipGuid) {
            var sql = "SELECT TOP 1 * FROM Siparis WHERE SipGuid = @SipGuid";
            var rs = await QueryAsync<Siparis>(sql, new { SipGuid = sipGuid });
            if (rs.Success && rs.Data != null) {
                var item = rs.Data.FirstOrDefault();
                if (item != null) return new SuccessDataResult<Siparis>(item);
            }
            return new ErrorDataResult<Siparis>("Sipariş bulunamadı.");
        }

        public Task<IDataResult<IEnumerable<Siparis>>> GetAktarilmamisList() {
            return GetListByWhere("WHERE COALESCE(Ent,0) = 0");
        }

        public Task<IDataResult<IEnumerable<Siparis>>> GetAktarilmisList() {
            return GetListByWhere("WHERE COALESCE(Ent,0) = 1");
        }
    }
}
