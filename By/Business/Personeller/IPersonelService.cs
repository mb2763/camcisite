using By.Entities.Personeller;
using By.QueryBuilder.Data;
using By.QueryBuilder.Result;

namespace By.Business.Personeller;
public interface IPersonelService:IBaseService<Personel> {
    Task<IDataResult<List<PersonelSec>>> GetPersoneSecList(bool? aktif = null);
    Task<IResult> SavePersonel(Personel mdl, bool update); 
    Task<IDataResult<List<string>>> GetPersoneAdiList(bool? aktif = null);
    Task<IDataResult<List<string>>> GetPersoneAdiListAll(bool? aktif = null);
 
}
