using By.Entities.CamSiparis;
using By.QueryBuilder.Data.MS;
using By.QueryBuilder.Logger;
using By.QueryBuilder.Models;
using By.QueryBuilder.Result;

namespace By.Business.CamSiparis {
    public class SatisSiparisHareketService : BaseServiceMS<SatisSiparisHareket>, ISatisSiparisHareketService {
        public SatisSiparisHareketService(ConnectionStringModel model, ILogManager logger) : base(model, logger) { }

        public async Task<IDataResult<IEnumerable<SatisSiparisHareket>>> GetBySipId(Guid sipId) {
            var sql = $"SELECT * FROM SatisSiparisHareket WHERE SipId = '{sipId}' ORDER BY Boy DESC, SatirNo ASC";
            return await QueryAsync<SatisSiparisHareket>(sql, null);
        }
    }
}
