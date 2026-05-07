using By.Entities.Plasiyer;
using By.Entities.Sysmond;
using By.QueryBuilder.Data.MS;
using By.QueryBuilder.Logger;
using By.QueryBuilder.Models;
using By.QueryBuilder.Result;

namespace By.Business.Plasiyer {
    public class DepoService : BaseServiceMS<Depo>, IDepoService {
        public DepoService(ConnectionStringModel model, ILogManager logger) : base(model, logger) { }

        public async Task<IDataResult<IEnumerable<Depo>>> GetAllList() {
            var sql = "SELECT * FROM Depo ORDER BY DepoKodu";
            return await QueryAsync<Depo>(sql, null);
        }

        public async Task<List<SysmondDepoModel>> AraSysmondDepoList() {
            var sql = @"SELECT
                        0                       AS DEPO_ID,
                        CAST(DepoKodu AS NVARCHAR(20)) AS DEPO_KOD,
                        DepoAdi                 AS DEPO_ADI
                    FROM Depo
                    ORDER BY DepoKodu";

            var rs = await QueryAsync<SysmondDepoModel>(sql, null);
            if (!rs.Success || rs.Data == null) return new List<SysmondDepoModel>();
            return rs.Data.ToList();
        }
    }
}
