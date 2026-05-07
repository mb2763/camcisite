using By.Entities.Plasiyer;
using By.QueryBuilder.Data.MS;
using By.QueryBuilder.Logger;
using By.QueryBuilder.Models;
using By.QueryBuilder.Result;

namespace By.Business.Plasiyer {
    public class CariBakiyeService : BaseServiceMS<CariBakiye>, ICariBakiyeService {
        public CariBakiyeService(ConnectionStringModel model, ILogManager logger) : base(model, logger) { }

        public async Task<IDataResult<CariBakiye>> GetByCariKodu(string cariKodu) {
            var sql = "SELECT TOP 1 * FROM CariHesapBakiye WHERE CariKodu = @CariKodu";
            var rs = await QueryAsync<CariBakiye>(sql, new { CariKodu = cariKodu });
            if (rs.Success && rs.Data != null) {
                var item = rs.Data.FirstOrDefault();
                if (item != null) return new SuccessDataResult<CariBakiye>(item);
            }
            return new ErrorDataResult<CariBakiye>("Bakiye bulunamadı.");
        }
    }
}
