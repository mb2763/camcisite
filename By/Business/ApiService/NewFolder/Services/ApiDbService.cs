using By.Business.ApiService.NewFolder.BaseServices;
using By.Entities.Kullanicilar;
using By.QueryBuilder.Result;

namespace By.Business.ApiService.NewFolder.Services {
    public class ApiDbService {
        IBaseApiService? Srv;
        public ApiDbService(IBaseApiService? apiBase) {
            Srv = apiBase;
        }

        public async Task<IDataResult<List<T>>> GetDataListPro<T>(string sql) {
            string url =  "ApiVT/GetDataListP";
            var rs = await Srv.ApiDbPostListAsync<T>(url, sql);
            return rs;
        }
        public async Task<IDataResult<List<T>>> GetDataListMikro<T>(string sql) {
            string url =   "ApiVT/GetDataListM";
            var rs = await Srv.ApiDbPostListAsync<T>(url, sql);
            return rs;
        }
        public async Task<IDataResult<List<T>>> GetDataListProZip<T>(string sql) {
            string url = "ApiVT/GetDataListPZip";
            var rs = await Srv.ApiDbPostZipAsync<List<T>>(url, sql);
            return rs;
        }
        public async Task<IDataResult<List<T>>> GetDataListMikroZip<T>(string sql) {
            string url = "ApiVT/GetDataListMZip";
            var rs = await Srv.ApiDbPostZipAsync<List<T>>(url, sql);
            return rs;
        }
         

        public async Task<IDataResult<T>> GetDataFirstPro<T>(string sql) {
            string url =   "ApiVT/GetDataFirstP";
            var rs = await Srv.ApiDbPostFirstAsync<T>(url, sql);
            return rs;
        }
        public async Task<IDataResult<T>> GetDataFirstMikro<T>(string sql) {
            string url =   "ApiVT/GetDataFirstM";
            var rs = await Srv.ApiDbPostFirstAsync<T>(url, sql);
            return rs;
        }


    }
}
