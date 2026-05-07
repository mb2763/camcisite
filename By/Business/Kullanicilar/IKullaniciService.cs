using By.Entities.Kullanicilar;
using By.QueryBuilder.Data;
using By.QueryBuilder.Result;

namespace By.Business.Kullanicilar;
public interface IKullaniciService : IBaseService<Kullanici> {
    Task<IDataResult<Kullanici>> GetKullaniciByKodu(string kodu);
    Task<IDataResult<IEnumerable<Kullanici>>> GetPersonelListNotAdmin();
    Task<IResult> SavePassword(Kullanici pas);
    Task<IDataResult<KullaniciUpdateModel>> GetPersonelPasModelByPerKodu(string perKodu);
    Task<IResult> SaveKullanici(Kullanici per, bool update);
    Task<IResult> SaveYetkili(Kullanici pas);
}
