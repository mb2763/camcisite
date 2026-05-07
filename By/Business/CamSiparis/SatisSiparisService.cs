using By.Entities.CamSiparis;
using By.QueryBuilder.Data.MS;
using By.QueryBuilder.Logger;
using By.QueryBuilder.Models;
using By.QueryBuilder.Result;

namespace By.Business.CamSiparis {
    public class SatisSiparisService : BaseServiceMS<SatisSiparis>, ISatisSiparisService {
        public SatisSiparisService(ConnectionStringModel model, ILogManager logger) : base(model, logger) { }

        public async Task<IDataResult<IEnumerable<SatisSiparis>>> GetListByWhere(string whereSql, bool silinenleriDahilEt = false) {
            // Soft-delete: varsayilan olarak silinenler haric.
            string baseFilter = silinenleriDahilEt ? "" : "ISNULL(Silindi,0)=0";
            string finalWhere;
            if (string.IsNullOrWhiteSpace(whereSql)) {
                finalWhere = string.IsNullOrEmpty(baseFilter) ? "" : "WHERE " + baseFilter;
            } else {
                var trimmed = whereSql.TrimStart();
                if (trimmed.StartsWith("WHERE", StringComparison.OrdinalIgnoreCase)) {
                    finalWhere = string.IsNullOrEmpty(baseFilter) ? trimmed : trimmed + " AND " + baseFilter;
                } else {
                    finalWhere = string.IsNullOrEmpty(baseFilter) ? "WHERE " + trimmed : "WHERE " + trimmed + " AND " + baseFilter;
                }
            }
            var sql = $"SELECT * FROM SatisSiparis {finalWhere} ORDER BY KayitTarihi DESC";
            return await QueryAsync<SatisSiparis>(sql, null);
        }

        public async Task<IDataResult<SatisSiparis>> GetById(Guid id) {
            var sql = $"SELECT TOP 1 * FROM SatisSiparis WHERE Id = '{id}'";
            var rs = await QueryAsync<SatisSiparis>(sql, null);
            if (rs.Success && rs.Data != null) {
                var item = rs.Data.FirstOrDefault();
                if (item != null)
                    return new SuccessDataResult<SatisSiparis>(item);
            }
            return new ErrorDataResult<SatisSiparis>("Kayıt bulunamadı.");
        }
    }
}
