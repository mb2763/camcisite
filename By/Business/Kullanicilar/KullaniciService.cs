using By.Entities.Kullanicilar;
using By.QueryBuilder.Data.MS;
using By.QueryBuilder.Logger;
using By.QueryBuilder.Models;
using By.QueryBuilder.Result;
using System;

namespace By.Business.Kullanicilar;
public class KullaniciService : BaseServiceMS<Kullanici>, IKullaniciService {
    public KullaniciService(ConnectionStringModel model, ILogManager _ilogger) : base(model, _ilogger) {
    }

    public async Task<IDataResult<Kullanici>>  GetKullaniciByKodu(string kodu) {
        string wheresql = @" where KullaniciAdi ='" + kodu + "'"; 
        var rs = await SelectFirstWhereAsync(wheresql);
        return rs;
    }
    public async Task<IDataResult<IEnumerable<Kullanici>>> GetPersonelListNotAdmin() {
        string orderby = " ORDER BY KullaniciAdi";
        string sql = @"SELECT * FROM Kullanici  WITH (NOLOCK) where (KullaniciAdi <> 'Admin' AND KullaniciAdi <>'ADMIN' AND KullaniciAdi <> 'ADMİN')  " + orderby;
        var rs = await QueryAsync<Kullanici>(sql, null);
        return rs;
    } 
    public async Task<IResult> SavePassword(Kullanici pas) { 
        var pasSql = @"   UPDATE Kullanici SET   Sifre = @Sifre   WHERE Id = @Id ";
        var rss = await ExecuteAsync(pasSql, pas);
        return rss;
    }
    public async Task<IDataResult<KullaniciUpdateModel>> GetPersonelPasModelByPerKodu(string perKodu) { 
        string sql = @"SELECT * FROM Kullanici  WITH (NOLOCK) where KullaniciAdi ='" + perKodu + "'";
        var rs = await QueryFirstAsync<KullaniciUpdateModel>(sql, null);
        return rs; 
    }

    public async Task<IResult> SaveKullanici(Kullanici per, bool update) {
        var kontrol = await KayitEdilmismi(per.KullaniciAdi, per.Id, update);
        if (!kontrol.Success)  return kontrol;
 
        var rs = await InsertOrUpdateAsync(per);
        return rs;
    }
    public async Task<IResult> SaveYetkili(Kullanici pas) {
        var pasSql = @" UPDATE Kullanici SET Yetkili = @Yetkili WHERE Id = @Id ";
        var rs = await ExecuteAsync(pasSql, pas);
        return rs;
    }
    private async Task<IResult> KayitEdilmismi(string kullaniciAdi, Guid? id, bool update) {
        string tabloAdi = "dbo.Kullanici";
        string idAdi = "Id";
        string sql = $@"Select Count(*) From {tabloAdi} where  KullaniciAdi='{kullaniciAdi}' ";
        if (update) {
            sql = $@"Select Count(*) From {tabloAdi} where {idAdi} <>'{id}' and  KullaniciAdi='{kullaniciAdi}' ";
        }
        var rs = await QueryFirstAsync<int>(sql, null);
        if (!rs.Success) {
            return new ErrorResult(rs.Message);
        } else if (rs.Data > 0) {
            return new ErrorResult("Kod Daha Once Kayıt Edilmiş.");
        }
        return new SuccessResult();
    }

  

}
