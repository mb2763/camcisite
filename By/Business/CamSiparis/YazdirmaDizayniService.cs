using By.Entities.CamSiparis;
using By.QueryBuilder.Data.MS;
using By.QueryBuilder.Logger;
using By.QueryBuilder.Models;
using By.QueryBuilder.Result;

namespace By.Business.CamSiparis {
    public class YazdirmaDizayniService : BaseServiceMS<YazdirmaDizayni>, IYazdirmaDizayniService {
        public YazdirmaDizayniService(ConnectionStringModel model, ILogManager logger) : base(model, logger) { }

        public async Task<IDataResult<IEnumerable<YazdirmaDizayni>>> GetListByWhere(string whereSql) {
            var sql = $"SELECT * FROM YazdirmaDizayni {whereSql} ORDER BY VarsayilanMi DESC, Adi ASC";
            return await QueryAsync<YazdirmaDizayni>(sql, null);
        }

        public async Task<IDataResult<YazdirmaDizayni>> GetById(Guid id) {
            var sql = $"SELECT TOP 1 * FROM YazdirmaDizayni WHERE Id = '{id}'";
            var rs = await QueryAsync<YazdirmaDizayni>(sql, null);
            if (rs.Success && rs.Data != null) {
                var item = rs.Data.FirstOrDefault();
                if (item != null)
                    return new SuccessDataResult<YazdirmaDizayni>(item);
            }
            return new ErrorDataResult<YazdirmaDizayni>("Kayıt bulunamadı.");
        }
    }
}
