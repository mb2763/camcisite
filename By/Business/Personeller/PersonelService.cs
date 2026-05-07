using By.Entities.Personeller;
using By.QueryBuilder.Data.MS;
using By.QueryBuilder.Logger;
using By.QueryBuilder.Models;
using By.QueryBuilder.Result;

namespace By.Business.Personeller;
public class PersonelService :BaseServiceMS<Personel> , IPersonelService {
        public PersonelService(ConnectionStringModel model, ILogManager ilogger) : base(model, ilogger) { }
    public async Task<IResult> SavePersonel(Personel mdl, bool update) {
        var kontrol = await KayitEdilmismi(mdl.AdiSoyadi, mdl.Id, update);
        if (!kontrol.Success) return kontrol;
        var rs = await InsertOrUpdateAsync(mdl);
        return rs;
    }

    private async Task<IResult> KayitEdilmismi(string kodu, Guid? id, bool update) {
        string tabloAdi = "dbo.Personel";
        string idAdi = "Id";
        string sql = $@"Select Count(*) From {tabloAdi} where  AdiSoyadi='{kodu}' ";
        if (update) {
            sql = $@"Select Count(*) From {tabloAdi} where {idAdi} <>'{id}' and  AdiSoyadi='{kodu}' ";
        }
        var rs = await QueryFirstAsync<int>(sql, null);
        if (!rs.Success) {
            return new ErrorResult(rs.Message);
        } else if (rs.Data > 0) {
            return new ErrorResult("Kod Daha Once Kayıt Edilmiş.");
        }
        return new SuccessResult();
    }

  
    public async Task<IDataResult<List<PersonelSec>>> GetPersoneSecList(bool? aktif = null) {
        // "Satış Personeli"  "Şef"  "Müdür" 

        string aktifSql = "   ";
        if (aktif != null) {
            if (aktif == true) {
                aktifSql = " and Aktif = 1 ";
            } else {
                aktifSql = " and Aktif = 0 ";
            }
        }
        string where = " where 1 = 1 " + aktifSql;
        string sql = @" SELECT   Id ,  AdiSoyadi    FROM  dbo.Personel  " + where + "   Order By AdiSoyadi ";
        var rs = await QueryAsync<PersonelSec>(sql, null);
        if (rs.IsError) {
            return new ErrorDataResult<List<PersonelSec>>(rs.Message);
        }
        if (rs.Data == null) {
            return new SuccessDataResult<List<PersonelSec>>(new List<PersonelSec>());
        }
        return new SuccessDataResult<List<PersonelSec>>(rs.Data.ToList());
    }

    public async Task<IDataResult<List<string>>> GetPersoneAdiList(bool? aktif = null) {
        // "Satış Personeli"  "Şef"  "Müdür" 

        string aktifSql = "   ";
        if (aktif != null) {
            if (aktif == true) {
                aktifSql = " and Aktif = 1 ";
            } else {
                aktifSql = " and Aktif = 0 ";
            }
        }
        string where = " where Gorevi ='Satış Personeli' " + aktifSql;
        string sql = @" SELECT     AdiSoyadi    FROM  dbo.Personel  " + where + "   Order By AdiSoyadi ";
        var rs = await QueryAsync<string>(sql, null);
        if (rs.IsError) {
            return new ErrorDataResult<List<string>>(rs.Message);
        }
        if (rs.Data == null) {
            return new SuccessDataResult<List<string>>(new List<string>());
        }
        return new SuccessDataResult<List<string>>(rs.Data.ToList());
    }
   public async Task<IDataResult<List<string>>> GetPersoneAdiListAll(bool? aktif = null) {
        // "Satış Personeli"  "Şef"  "Müdür" 

        string aktifSql = "   ";
        if (aktif != null) {
            if (aktif == true) {
                aktifSql = " and Aktif = 1 ";
            } else {
                aktifSql = " and Aktif = 0 ";
            }
        }
        string where = " where 1=1 " + aktifSql;
        string sql = @" SELECT     AdiSoyadi    FROM  dbo.Personel  " + where + "   Order By AdiSoyadi ";
        var rs = await QueryAsync<string>(sql, null);
        if (rs.IsError) {
            return new ErrorDataResult<List<string>>(rs.Message);
        }
        if (rs.Data == null) {
            return new SuccessDataResult<List<string>>(new List<string>());
        }
        return new SuccessDataResult<List<string>>(rs.Data.ToList());
    }
 
  
}
