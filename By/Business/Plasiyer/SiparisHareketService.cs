using By.Entities.Plasiyer;
using By.QueryBuilder.Data.MS;
using By.QueryBuilder.Logger;
using By.QueryBuilder.Models;
using By.QueryBuilder.Result;

namespace By.Business.Plasiyer {
    public class SiparisHareketService : BaseServiceMS<SiparisHareket>, ISiparisHareketService {
        public SiparisHareketService(ConnectionStringModel model, ILogManager logger) : base(model, logger) { }

        public async Task<IDataResult<IEnumerable<SiparisHareket>>> GetBySipGuid(Guid sipGuid) {
            var sql = "SELECT * FROM SiparisHareket WHERE SipGuid = @SipGuid";
            return await QueryAsync<SiparisHareket>(sql, new { SipGuid = sipGuid });
        }
    }
}
