 
using By.Entities.Ayarlar;
using By.QueryBuilder.Data;
using By.QueryBuilder.Result;

namespace By.Business.Ayarlar;
public interface IAyarService:IBaseService<Ayar>
    {
    Task<IDataResult<IEnumerable<Ayar>>> GetAyarList(string sor = ""); 
    IResult UpdateAyar(Ayar ayar);
    IResult UpdateAyar(List<Ayar> ayarlar); 
    }
