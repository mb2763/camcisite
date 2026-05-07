using By.Business.ApiService.Services;
using By.QueryBuilder.Result;
namespace By.Business.ApiService  {
    public class ApiDbService {
        BaseApiService? Srv;
        public ApiDbService(BaseApiService? apiBase) {
            Srv = apiBase;
            }
        public async Task<IDataResult<List<T>>> GetDbDataList<T>(string sql) {
            string url = "ApiVT/GetDataList";
            var rs = await Srv.ApiDbPostListAsync<T>(url, sql);
            return rs;
            }
        public async Task<IDataResult<List<T>>> GetDbDataListZip<T>(string sql) {
            string url = "ApiVT/GetDataListZip";
            var rs = await Srv.ApiDbPostZipAsync<List<T>>(url, sql);
            return rs;
            }
        public async Task<IDataResult<T>> GetDbDataFirst<T>(string sql) {
            string url = "ApiVT/GetDataFirst";
            var rs = await Srv.ApiDbPostFirstAsync<T>(url, sql);
            return rs;
            }

        public async Task<IDataResult<string>> PostDbModelAsync<T>(string sql, T? data) {
            string url = "ApiVT/PostModel";
            var rs = await Srv.ApiPostModelAsync<T>(url, sql, data);
            return rs;
            }
        }
    }