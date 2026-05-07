using By.Entities.Plasiyer;
using By.QueryBuilder.Data.MS;
using By.QueryBuilder.Logger;
using By.QueryBuilder.Models;
using By.QueryBuilder.Result;

namespace By.Business.Plasiyer {
    public class StokMiktarService : BaseServiceMS<StokMiktar>, IStokMiktarService {
        public StokMiktarService(ConnectionStringModel model, ILogManager logger) : base(model, logger) { }

        public async Task<IDataResult<StokMiktar>> GetByStokKodu(string stokKodu) {
            var sql = "SELECT TOP 1 * FROM StokMiktar WHERE StokKodu = @StokKodu";
            var rs = await QueryAsync<StokMiktar>(sql, new { StokKodu = stokKodu });
            if (rs.Success && rs.Data != null) {
                var item = rs.Data.FirstOrDefault();
                if (item != null) return new SuccessDataResult<StokMiktar>(item);
            }
            return new ErrorDataResult<StokMiktar>("Stok miktari bulunamadı.");
        }
    }
}
