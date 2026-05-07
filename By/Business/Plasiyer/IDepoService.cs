using By.Entities.Plasiyer;
using By.Entities.Sysmond;
using By.QueryBuilder.Data;
using By.QueryBuilder.Result;

namespace By.Business.Plasiyer {
    public interface IDepoService : IBaseService<Depo> {
        Task<IDataResult<IEnumerable<Depo>>> GetAllList();

        // Local DB (FaturaRaporDB) uzerinden Depo listesi. UI'daki SysmondDepoModel'e maple donusturur.
        Task<List<SysmondDepoModel>> AraSysmondDepoList();
    }
}
