using By.Entities.Plasiyer;
using By.Entities.Sysmond;
using By.QueryBuilder.Data;
using By.QueryBuilder.Result;

namespace By.Business.Plasiyer {
    public interface IStokService : IBaseService<Stok> {
        Task<IDataResult<IEnumerable<Stok>>> GetListByWhere(string whereSql);
        Task<IDataResult<Stok>> GetByKodu(string stokKodu);

        // Local DB (FaturaRaporDB) uzerinden Stok+StokFiyat+StokMiktar JOIN ile arama.
        // UI'daki SysmondStokFiyatGor modeline maple donusturur.
        Task<List<SysmondStokFiyatGor>> AraSysmondList(string ara, int limit = 200);
        Task<SysmondStokFiyatGor?> BarkoddanBulSysmond(string barkod);
    }
}
