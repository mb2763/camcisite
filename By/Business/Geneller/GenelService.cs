
using By.Business.Ayarlar;  
using By.Entities.Ayarlar;
using By.QueryBuilder.Result;

namespace By.Business.Geneller;
public class GenelService : IGenelService {
    IAyarService AyarService { get; set; } 
    public GenelService(IAyarService ayarService) {
        AyarService = ayarService;
    }

  
    public async Task<IDataResult<Ayar>> GetAyar(string sor = "") {      
        var rs = await AyarService.SelectFirstWhereAsync(sor );
        return rs; 
    }
    public async Task<IDataResult<IEnumerable<Ayar>>> GetAyarList(string sor = "") {
        var rs = await AyarService.SelectListWhereAsync(sor);
        return rs; 
    }

  
}
