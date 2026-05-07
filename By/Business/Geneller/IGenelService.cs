 
using By.Entities.Ayarlar;
using By.QueryBuilder.Result;

namespace By.Business.Geneller;
public interface IGenelService {
   
    Task<IDataResult<Ayar>> GetAyar(string sor = "");
    Task<IDataResult<IEnumerable<Ayar>>> GetAyarList(string sor = ""); 
}
