using By.Business.Kullanicilar;
using By.Entities.Kullanicilar;
using By.QueryBuilder.Result;

namespace ByUI.Services.Auth;

public class AccountManager {
    private readonly IKullaniciService _service;
    private readonly IConfiguration _configuration;
    string _masterKey = "";
    public AccountManager(IKullaniciService service, IConfiguration configuration) {
        _configuration = configuration;
        _masterKey = _configuration["MasterKey"];
        _service = service;
    }
    public async Task<IDataResult<Kullanici>> UserLoginAsyn(LoginDTo ent) {
        string tuz = Kullanici.GetTuz();
        var rs = await _service.GetKullaniciByKodu(ent.UserName);
        if (!rs.Success) return new ErrorDataResult<Kullanici>(rs.Message, rs.Code);
        Kullanici pers = rs.Data;
        if (pers == null) {
            return new ErrorDataResult<Kullanici>("Kullanıcı Adı veya Şifre Hatalı", 400);
        }
        var pas = Kullanici.Sifrele64(ent.Password, tuz);
        if (pas != pers.Sifre) {
            return new ErrorDataResult<Kullanici>("Kullanıcı Adı veya Şifre Hatalı", 400);
        }
        return new SuccessDataResult<Kullanici>(pers);
    }

}
