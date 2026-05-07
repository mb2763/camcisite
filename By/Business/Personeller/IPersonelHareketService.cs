 
using By.Entities.Personeller;
using By.QueryBuilder.Data;
using By.QueryBuilder.Result;

namespace By.Business.Personeller;
public interface IPersonelHareketService : IBaseService<PersonelHareket> {
    Task<IDataResult<IEnumerable<PersonelHareket>>> GetPersonelHareketler(string andwhere = "", string wheretrh = "", DateTime? basTarihi = null);
    Task<IDataResult<PersonelHareket>> GetPersonelHareketById(Guid id);
 
    Task<IResult> SavePersonelHareket(PersonelHareket mdl, bool update);
    Task<IResult> DeletePersonelHareket(PersonelHareket mdl);
}
