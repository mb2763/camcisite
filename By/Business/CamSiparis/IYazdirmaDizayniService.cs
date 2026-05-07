using By.Entities.CamSiparis;
using By.QueryBuilder.Data;
using By.QueryBuilder.Result;

namespace By.Business.CamSiparis {
    public interface IYazdirmaDizayniService : IBaseService<YazdirmaDizayni> {
        Task<IDataResult<IEnumerable<YazdirmaDizayni>>> GetListByWhere(string whereSql);
        Task<IDataResult<YazdirmaDizayni>> GetById(Guid id);
    }
}
