using By.Entities.Plasiyer;
using By.QueryBuilder.Data;
using By.QueryBuilder.Result;

namespace By.Business.Plasiyer {
    public interface IStokFiyatService : IBaseService<StokFiyat> {
        Task<IDataResult<IEnumerable<StokFiyat>>> GetByStokKodu(string stokKodu);
        Task<IDataResult<StokFiyat>> GetByStokKoduAndCariKodu(string stokKodu, string cariKodu);
    }
}
