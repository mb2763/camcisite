using By.Entities.Kullanicilar;
using By.QueryBuilder.Data;
using By.QueryBuilder.Data.MS;
using By.QueryBuilder.Logger;
using By.QueryBuilder.Models;
using By.QueryBuilder.Result; 

namespace By.Business.Kullanicilar;
 public  class KullaniciIzinService:BaseServiceMS<KullaniciIzin> , IKullaniciIzinService {
        public KullaniciIzinService(ConnectionStringModel model, ILogManager ilogger) : base(model, ilogger) { }


    public async Task<IDataResult<KullaniciYetkiler>> GetKullaniciYetkiler(string kulAdi) {
        var rsKul = await GetKullaniciIzinler(kulAdi);
        if (rsKul.IsError) return new ErrorDataResult<KullaniciYetkiler>(rsKul.Message);
        if (rsKul.Data == null) return new ErrorDataResult<KullaniciYetkiler>("Kullanıcı Bulunamadı.");

        var dt = KullaniciYetkiler.GetYetkiler(rsKul.Data.ToList());
        return new SuccessDataResult<KullaniciYetkiler>(dt);
    }
    public async Task<IDataResult<IEnumerable<KullaniciIzinModel>>> GetKullaniciIzinler(Guid kulId) {
        string orderby = " ORDER BY YT.Modul,YT.Kodu ";
        string sql = @" SELECT  COALESCE(IZ.Id,0x0 ) AS Id  ,YT.Id as YetId , YT.Modul, YT.Kodu, YT.Aciklama, COALESCE (IZ.Durum, 0) AS Durum , COALESCE( IZ.KulId ,0x0) AS  PerId  
           FROM dbo.YetkiAdi YT  LEFT OUTER JOIN   dbo.KullaniciIzin IZ ON (IZ.YetId = YT.Id AND IZ.KulId = '" + kulId + "')" + orderby;
        var rs = await QueryAsync<KullaniciIzinModel>(sql, null);
        return rs;
    }
     public async Task<IDataResult<IEnumerable<KullaniciIzinModel>>> GetKullaniciIzinler(string kulAdi  ) {
        var sqlKullanici = "select Id From Kullanici where KullaniciAdi ='"+ kulAdi + "'";
        var rsKul = await QueryFirstAsync<Guid>(sqlKullanici, null);
        if (rsKul.IsError) {
            return new ErrorDataResult<IEnumerable<KullaniciIzinModel>>(rsKul.Message);
        }
        if (rsKul.Data==null) {
            return new ErrorDataResult<IEnumerable<KullaniciIzinModel>>("Kullanıcı Bulunamadı.");
        }
        var kulId = (Guid)rsKul.Data;
        string orderby = " ORDER BY YT.Modul,YT.Kodu ";
        string sql = @" SELECT  COALESCE(IZ.Id,0x0 ) AS Id  ,YT.Id as YetId , YT.Modul, YT.Kodu, YT.Aciklama, COALESCE (IZ.Durum, 0) AS Durum , COALESCE( IZ.KulId ,0x0) AS  PerId  
        FROM dbo.YetkiAdi YT
        LEFT OUTER JOIN   dbo.KullaniciIzin IZ ON (IZ.YetId = YT.Id AND IZ.KulId = '" + kulId + "')" + orderby;
        var rs = await QueryAsync<KullaniciIzinModel>(sql, null);
        return rs;
    }
       public async Task<IDataResult<bool>> GetKullaniciYetkilimi(string kulAdi  ) {
        var sqlKullanici = "select coalesce(Yetkili,0) From Kullanici where KullaniciAdi ='"+ kulAdi + "'";
        var rsKul = await QueryFirstAsync<bool>(sqlKullanici, null);
        if (rsKul.IsError) {
            return new ErrorDataResult<bool>(rsKul.Message);
        } 
        return rsKul;
    }

    public async Task<IResult> SaveKullaniciIzinler(List<KullaniciIzinModel> mdls) {
        var lis = new List<KullaniciIzin>();

        foreach (var itm in mdls) {
            if (itm.Id==null ||itm.Id==Guid.Empty) {
                itm.Id=ByGuid.NewGuid();
            }
            lis.Add(new KullaniciIzin() { Id=itm.Id, YetId =itm.YetId, KulId = itm.KulId ,Durum= itm.Durum});
        } 
        var rs = await InsertOrUpdateAsync(lis);
        return rs;
    }
}
