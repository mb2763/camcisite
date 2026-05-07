using By.Entities.Plasiyer;
using By.QueryBuilder.Data;
using By.QueryBuilder.Result;

namespace By.Business.Plasiyer {
    public interface ISiparisService : IBaseService<Siparis> {
        Task<IDataResult<IEnumerable<Siparis>>> GetListByWhere(string whereSql);
        Task<IDataResult<Siparis>> GetById(Guid sipGuid);
        Task<IDataResult<IEnumerable<Siparis>>> GetAktarilmamisList();
        Task<IDataResult<IEnumerable<Siparis>>> GetAktarilmisList();
    }
}
