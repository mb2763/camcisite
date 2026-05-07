using By.Business.ApiService.Services;
using By.QueryBuilder.Result;
namespace By.Business.ApiService {
    public class ApiGenelService {
        BaseApiService? Srv;
        public ApiGenelService(BaseApiService? apiBase) {
            Srv = apiBase;
            }
        /*
           Dictionary<string, object> prm = new Dictionary<string, object>();
           prm.Add("andwhere", andwhere.ToString());
         */
        public async Task<IDataResult<T>> GetDataFirst<T>(string url, Dictionary<string, object> prm) {
            var rs = await Srv.ApiGetFirstTokenAsync<T>(url, prm);
            return rs;
            }
        public async Task<IDataResult<List<T>>> GetDataList<T>(string url, Dictionary<string, object> prm) {
            var rs = await Srv.ApiGetListTokenAsync<T>(url, prm);
            return rs;
            }
        public async Task<IDataResult<List<T>>> GetDataListZip<T>(string url, Dictionary<string, object> prm) {
            var rs = await Srv.ApiGetZipTokenAsync<List<T>>(url, prm);
            return rs;
            }
        public async Task<IDataResult<string>> ApiSaveAsync<T>(string url, T? ent, Dictionary<string, object> prm = null) {
            var rs = await Srv.ApiSaveTokenAsync<T>(url, ent, prm);
            return rs;
            }
        public async Task<IDataResult<string>> ApiSaveListAsync<T>(string url, List<T> ents, Dictionary<string, object> prm = null) {
            var rs = await Srv.ApiSaveListTokenAsync<T>(url, ents, prm);
            return rs;
            }
        public  IDataResult<string> ApiSave<T>(string url, T? ent, Dictionary<string, object> prm = null) {
            var rs =  Srv.ApiSaveToken<T>(url, ent, prm);
            return rs;
            }
        public  IDataResult<string> ApiSaveList<T>(string url, List<T> ents, Dictionary<string, object> prm = null) {
            var rs =  Srv.ApiSaveListToken<T>(url, ents, prm);
            return rs;
            }
        }
    } 