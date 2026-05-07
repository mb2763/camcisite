using By.Entities.Plasiyer;
using By.QueryBuilder.Data;
using By.QueryBuilder.Result;

namespace By.Business.Plasiyer {
    public interface ISiparisHareketService : IBaseService<SiparisHareket> {
        Task<IDataResult<IEnumerable<SiparisHareket>>> GetBySipGuid(Guid sipGuid);
    }
}
