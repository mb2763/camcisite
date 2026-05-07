using By.Entities.Plasiyer;
using By.QueryBuilder.Data;
using By.QueryBuilder.Result;

namespace By.Business.Plasiyer {
    public interface ICariBakiyeService : IBaseService<CariBakiye> {
        Task<IDataResult<CariBakiye>> GetByCariKodu(string cariKodu);
    }
}
