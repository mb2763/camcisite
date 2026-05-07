using By.Entities.CamSiparis;
using By.QueryBuilder.Data;
using By.QueryBuilder.Result;

namespace By.Business.CamSiparis {
    public interface ISatisSiparisHareketService : IBaseService<SatisSiparisHareket> {
        Task<IDataResult<IEnumerable<SatisSiparisHareket>>> GetBySipId(Guid sipId);
    }
}
