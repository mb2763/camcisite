using By.Entities.Fatura;
using By.QueryBuilder.Data;
using By.QueryBuilder.Result;

namespace By.Business.Faturalar {
    public interface IFaturaRaporService : IBaseService<FaturaRapor> {
        Task<IDataResult<IEnumerable<FaturaRapor>>> GetRaporListByWhere(string whereSql);
        }
    }
