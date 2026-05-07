using By.Entities.Plasiyer;
using By.Entities.Sysmond;
using By.QueryBuilder.Data;
using By.QueryBuilder.Result;

namespace By.Business.Plasiyer {
    public interface ICariService : IBaseService<Cari> {
        Task<IDataResult<IEnumerable<Cari>>> GetListByWhere(string whereSql);
        Task<IDataResult<Cari>> GetByKodu(string cariKodu);

        // Local DB (FaturaRaporDB) uzerinden Cari arama. UI'daki CariModel'e maple donusturur.
        Task<List<CariModel>> AraCariModelList(string ara, int limit = 100);

        // M001, M002, ... formatinda sonraki Cari kodunu uretir.
        // Site'de gecici kod olusturulur; Mikro'ya aktarildiginda gercek kod ile degistirilir.
        Task<string> SonrakiSiteCariKodu(string prefix = "M", int padDigits = 5);

        // Site'den yeni cari kart olusturur (Ent=0, EntCode boş, EntDate=null).
        // PlasiyerWebConnect daha sonra Mikro'ya aktarir ve EntCode'u Mikro koduyla doldurur.
        Task<IDataResult<Cari>> SiteCariEkle(Cari cari, string kullanici);
    }
}
