using By.Entities.Plasiyer;
using By.QueryBuilder.Data;
using By.QueryBuilder.Result;

namespace By.Business.Plasiyer {
    public interface IStokMiktarService : IBaseService<StokMiktar> {
        Task<IDataResult<StokMiktar>> GetByStokKodu(string stokKodu);
    }
}
