using By.Entities.Ayarlar;
using By.QueryBuilder.Data.MS;
using By.QueryBuilder.Logger;
using By.QueryBuilder.Models;
using By.QueryBuilder.Result;

namespace By.Business.Ayarlar;
public class AyarService : BaseServiceMS<Ayar>, IAyarService {
    public AyarService(ConnectionStringModel connModel, ILogManager _ilogger) : base(connModel, _ilogger) {

    }
    public async Task<IDataResult<IEnumerable<Ayar>>> GetAyarList(string where = "") {
        var rs = await SelectListWhereAsync(where);
        return rs;
    }
    public IResult UpdateAyar(Ayar mdl) {
        var rs = Update(mdl);
        return rs;
    }
    public IResult UpdateAyar(List<Ayar> mdl) {
        var rs = Update(mdl);
        return rs;
    }

}

