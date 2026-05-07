using By.Entities.Plasiyer;
using By.QueryBuilder.Data;
using By.QueryBuilder.Result;

namespace By.Business.CamSiparis {
    /// <summary>
    /// Plasiyer.Fatura ve Plasiyer.FaturaHareket tablolarini okuma servisi.
    /// Faturayi olusturma akisi SatisSiparisManager.FaturayaCevir tarafindan yapilir,
    /// bu servis sadece sorgu/listeleme amaciyla kullanilir.
    /// </summary>
    public interface IFaturaSorguService : IBaseService<Fatura> {
        Task<IDataResult<IEnumerable<Fatura>>> GetFaturaList(string whereSql, bool silinenleriDahilEt = false);
        Task<IDataResult<IEnumerable<FaturaHareket>>> GetFaturaHareketList(Guid fatGuid);
        Task<IDataResult<bool>> SoftDeleteFatura(Guid fatGuid, string kullanici);
        Task<IDataResult<bool>> RestoreFatura(Guid fatGuid);
    }
}
