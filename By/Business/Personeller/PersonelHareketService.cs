 
using By.Entities.Personeller;
using By.QueryBuilder.Data.MS;
using By.QueryBuilder.Logger;
using By.QueryBuilder.Models;
using By.QueryBuilder.Result;

namespace By.Business.Personeller;
public class PersonelHareketService : BaseServiceMS<PersonelHareket>, IPersonelHareketService {
    public PersonelHareketService(ConnectionStringModel model, ILogManager ilogger) : base(model, ilogger) { }
    public async Task<IDataResult<IEnumerable<PersonelHareket>>> GetPersonelHareketler(string andwhere = "", string wheretrh = "", DateTime? basTarihi = null) {
        List<PersonelHareket> lis = new List<PersonelHareket>();
        string basTarihiStr = "1900-01-01";
        if (basTarihiStr != null) {
            var t = (DateTime)basTarihi;
            basTarihiStr = t.Year.ToString() + "-" + t.Month.ToString().PadLeft(2, '0') + "-" + t.Day.ToString().PadLeft(2, '0');
        }
        string Devirwhere = " where 1 = 1 " + andwhere + " and Cast(Tarihi as Date) <= '" + basTarihiStr + "'";
        string sqlDev = $@" 
DECLARE @trh1 DATETIME   SET @trh1='{basTarihiStr}';
SELECT cast(0x0 AS UNIQUEIDENTIFIER) AS Id , PH.PerId, cast(@trh1 AS DATE) AS Tarihi, 'Devir' AS IslemTuru,sum(COALESCE(  PH.GirisTutar,0))  AS GirisTutar,sum(COALESCE(  PH.CikisTutar,0)) AS CikisTutar , 
cast(-1 AS FLOAT) AS Tipi, 'Devir' AS Aciklama, cast(0 AS FLOAT) AS Tutar, P.AdiSoyadi 
FROM  dbo.PersonelHareket PH left outer join Personel P on (P.Id =PH.PerId )  {Devirwhere}
GROUP BY PH.PerId,P.AdiSoyadi   ";
        var rsDev = await QueryAsync<PersonelHareket>(sqlDev, null);
        if (rsDev.IsError) {
            return new ErrorDataResult<IEnumerable<PersonelHareket>>(rsDev.Message);
        }
        double yuruyenbakiye = 0;
        foreach (var itm in rsDev.Data) {

            if (itm.GirisTutar != 0 || itm.CikisTutar != 0) {
                var tut = itm.GirisTutar - itm.CikisTutar;
                if (tut < 0) {
                    itm.GirisTutar = 0;
                    itm.CikisTutar = tut * -1;
                    itm.Tutar = tut * -1;
                    yuruyenbakiye += tut ;
                    itm.Bakiye = yuruyenbakiye;


                } else {
                    itm.Tutar = tut;
                    itm.GirisTutar = tut;
                    itm.CikisTutar = 0;
                    yuruyenbakiye += tut;
                    itm.Bakiye = yuruyenbakiye;
                }
                lis.Add(itm.Clone());
            }
        }
        /*   */
        /*   */
        string orderby = $" ORDER BY {nameof(PersonelHareket.Tarihi)}  Asc ";
        string where = "where 1 = 1 " + andwhere + wheretrh + orderby;

        string sql = $@"  SELECT  PH.*, P.AdiSoyadi  FROM  dbo.PersonelHareket PH left outer join Personel P on (P.Id =PH.PerId )  " + where;
        var rs = await QueryAsync<PersonelHareket>(sql, null);
        if (rs.IsError) {
            return new ErrorDataResult<IEnumerable<PersonelHareket>>(rs.Message);
        }
        foreach (var itm in rs.Data) {
            var tut = itm.GirisTutar - itm.CikisTutar;
            yuruyenbakiye += tut;
            itm.Bakiye = yuruyenbakiye;
            lis.Add(itm.Clone());
        }
         
        return new SuccessDataResult<IEnumerable<PersonelHareket>>(lis);
    }
    public async Task<IDataResult<PersonelHareket>> GetPersonelHareketById(Guid id) {

        string where = " Where PH.Id='" + id + "' ";
        string sql = $@"  SELECT  PH.Id ,PH.PerId, P.AdiSoyadi,PH.Tarihi, PH.IslemTuru, PH.GirisTutar, PH.CikisTutar, PH.Aciklama, PH.Tipi,  PH.Tutar  
             FROM  dbo.PersonelHareket PH left outer join Personel P on (PH.PerId =P.Id )  " + where;
        var rs = await QueryFirstAsync<PersonelHareket>(sql, null);
        return rs;
    }

  
    public async Task<IResult> SavePersonelHareket(PersonelHareket mdl, bool update) {

        var sql = GetInsertOrUpdateSqlWithId();
        var mdlList = new List<ExecuteTransactionModel>();
        mdlList.Add(new ExecuteTransactionModel(sql, mdl));
        var upsql = $@"DECLARE @perid UNIQUEIDENTIFIER 
SET @perid='{mdl.PerId}' 
UPDATE dbo.Personel SET Bakiye =
 (SELECT sum(COALESCE(HR.GirisTutar,0)) - sum(COALESCE(HR.CikisTutar,0)) AS Bakiye FROM dbo.PersonelHareket  HR WHERE Hr.PerId = @perid)
 WHERE  Id = @perid;
 SELECT Bakiye FROM dbo.Personel WHERE  Id = @perid; ";

        mdlList.Add(new ExecuteTransactionModel(upsql, null));
        var rss = await ExecuteTransactionAync(mdlList);
        return rss;
    }
    public async Task<IResult> DeletePersonelHareket(PersonelHareket mdl) {
        var sqlDel = GetDeleteSql();
        var mdlList = new List<ExecuteTransactionModel>();
        mdlList.Add(new ExecuteTransactionModel(sqlDel, mdl));
        var upsql = $@"DECLARE @perid UNIQUEIDENTIFIER 
SET @perid='{mdl.PerId}' 
UPDATE dbo.Personel SET Bakiye =
 (SELECT sum(COALESCE(HR.GirisTutar,0)) - sum(COALESCE(HR.CikisTutar,0)) AS Bakiye FROM dbo.PersonelHareket  HR WHERE Hr.PerId = @perid)
 WHERE  Id = @perid;
 SELECT Bakiye FROM dbo.Personel WHERE  Id = @perid; ";

        mdlList.Add(new ExecuteTransactionModel(upsql, null));
        var rss = await ExecuteTransactionAync(mdlList);
        return rss;
    }
}
