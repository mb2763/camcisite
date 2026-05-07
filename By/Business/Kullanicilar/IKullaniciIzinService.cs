using By.Entities.Kullanicilar;
using By.QueryBuilder.Data;
using By.QueryBuilder.Result;

namespace By.Business.Kullanicilar;
 public  interface IKullaniciIzinService :IBaseService<KullaniciIzin> {
    Task<IDataResult<bool>> GetKullaniciYetkilimi(string kulAdi);
    Task<IDataResult<KullaniciYetkiler>> GetKullaniciYetkiler(string kulAdi);
    Task<IDataResult<IEnumerable<KullaniciIzinModel>>> GetKullaniciIzinler(Guid kulId);
    Task<IDataResult<IEnumerable<KullaniciIzinModel>>> GetKullaniciIzinler(string kulAdi); 
    Task<IResult> SaveKullaniciIzinler(List<KullaniciIzinModel> mdls);
}
