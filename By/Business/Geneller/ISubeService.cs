using By.Entities.Geneller; 
using By.QueryBuilder.Data;
using By.QueryBuilder.Result;

namespace By.Business.Geneller;
public interface ISubeService :IBaseService<Sube> {

    Task<IDataResult<List<string>>> GetGrupAdiList(string alan, string where = "");
    Task<IResult> SaveSube(Sube mdl, bool update);
}
