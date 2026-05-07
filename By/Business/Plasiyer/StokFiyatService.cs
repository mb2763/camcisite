using By.Entities.Plasiyer;
using By.QueryBuilder.Data.MS;
using By.QueryBuilder.Logger;
using By.QueryBuilder.Models;
using By.QueryBuilder.Result;

namespace By.Business.Plasiyer {
    public class StokFiyatService : BaseServiceMS<StokFiyat>, IStokFiyatService {
        public StokFiyatService(ConnectionStringModel model, ILogManager logger) : base(model, logger) { }

        public async Task<IDataResult<IEnumerable<StokFiyat>>> GetByStokKodu(string stokKodu) {
            var sql = "SELECT * FROM StokFiyat WHERE StokKodu = @StokKodu ORDER BY OdemeKodu, BirimPntr";
            return await QueryAsync<StokFiyat>(sql, new { StokKodu = stokKodu });
        }

        public async Task<IDataResult<StokFiyat>> GetByStokKoduAndCariKodu(string stokKodu, string cariKodu) {
            var sql = @"SELECT TOP 1 * FROM StokFiyat
                        WHERE StokKodu = @StokKodu AND (CariKodu = @CariKodu OR COALESCE(CariKodu,'') = '')
                        ORDER BY CASE WHEN CariKodu = @CariKodu THEN 0 ELSE 1 END";
            var rs = await QueryAsync<StokFiyat>(sql, new { StokKodu = stokKodu, CariKodu = cariKodu });
            if (rs.Success && rs.Data != null) {
                var item = rs.Data.FirstOrDefault();
                if (item != null) return new SuccessDataResult<StokFiyat>(item);
            }
            return new ErrorDataResult<StokFiyat>("Fiyat bulunamadı.");
        }
    }
}
