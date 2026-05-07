using By.Entities.Etiketler;
using By.Entities.Fatura;
using By.QueryBuilder.Data.MS;
using By.QueryBuilder.Logger;
using By.QueryBuilder.Models;
using By.QueryBuilder.Result;

namespace By.Business.Faturalar {
    public class FaturaRaporService : BaseServiceMS<FaturaRapor>, IFaturaRaporService {
        public FaturaRaporService(ConnectionStringModel model, ILogManager _ilogger) : base(model, _ilogger) {
            }

        public async Task<IDataResult<IEnumerable<FaturaRapor>>> GetRaporListByWhere(string whereSql) {
            var sql = $"SELECT * FROM FaturaRapor {whereSql}";
            var rs = await QueryAsync<FaturaRapor>(sql, null);
            return rs;
            }
        }
    }
