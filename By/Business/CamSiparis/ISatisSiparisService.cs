using By.Entities.CamSiparis;
using By.QueryBuilder.Data;
using By.QueryBuilder.Result;

namespace By.Business.CamSiparis {
    public interface ISatisSiparisService : IBaseService<SatisSiparis> {
        Task<IDataResult<IEnumerable<SatisSiparis>>> GetListByWhere(string whereSql, bool silinenleriDahilEt = false);
        Task<IDataResult<SatisSiparis>> GetById(Guid id);
    }
}
